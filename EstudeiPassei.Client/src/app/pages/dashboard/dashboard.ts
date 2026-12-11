import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HeaderComponent } from '../../components/layout/header/header';
import { FooterComponent } from '../../components/layout/footer/footer';
import { IconComponent } from '../../components/ui/icon/icon.component';
import { AuthService } from '../../services/auth.service';
import { DashboardSyncService } from '../../services/dashboard-sync.service';
import { Subscription } from 'rxjs';
import { criarEspacosDemo } from '../../data/demo-workspaces.data';

export interface Tarefa {
  id: number;
  titulo: string;
  concluida: boolean;
  anotacoes?: string;
}

export interface Flashcard {
  id: number;
  frente: string;
  verso: string;
  pontuacao: number;
  proximaRevisao: number;
}

export interface EspacoTrabalho {
  id: number;
  nome: string;
  abaAtiva: 'tarefas' | 'anotacoes' | 'flashcards';
  tarefas: Tarefa[];
  anotacoes: string;
  flashcards: Flashcard[];
}

const DEMO_STORAGE_KEY = 'ep_demo_workspaces_v1';
const DEMO_ACTIVE_KEY  = 'ep_demo_activeWorkspaceId_v1';

@Component({
  selector: 'app-dashboard',
  imports: [HeaderComponent, FooterComponent, IconComponent, CommonModule, FormsModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class DashboardComponent implements OnInit, OnDestroy {
  nomeUsuarioAtual: string = '';
  private subUsuario!: Subscription;

  espacos: EspacoTrabalho[] = [];
  espacoAtivoId: number | null = null;
  modalEspacoAberto = false;
  espacoEditandoId: number | null = null;
  nomeNovoEspaco = '';

  tituloNovaTarefa = '';
  tarefaEditandoId: number | null = null;
  tituloTarefaEditando = '';

  tarefaArrastadaId: number | null = null;
  tarefaAlvoId: number | null = null;

  modalAnotacoesTarefa: { tarefa: Tarefa; anotacoes: string } | null = null;

  novaFrenteCartao = '';
  novoVersoCartao  = '';
  estaRevisando  = false;
  filaRevisao: Flashcard[] = [];
  indiceRevisao  = 0;
  cartaoVirado    = false;
  mostrarAddCartao  = false;
  cartaoEditandoId: number | null = null;
  frenteCartaoEditando = '';
  versoCartaoEditando  = '';

  tempoFoco = 25 * 60;
  timerRodando = false;
  private intervaloTimer: any;

  statusPersistencia: 'local' | 'carregando' | 'salvando' | 'salvo' | 'erro' = 'local';
  private timerSync: any;
  private syncPendente = false;

  constructor(
    private authService: AuthService,
    private dashboardSync: DashboardSyncService
  ) {}

  ngOnInit() {
    this.subUsuario = this.authService.usuarioAtual$.subscribe((user: any) => {
      if (user) {
        this.nomeUsuarioAtual = (user as any).nome || (user as any).Nome || '';
      }
    });

    if (this.ehModoDemo) {
      this.statusPersistencia = 'local';
      this.carregarDoStorage();
    } else {
      this.carregarDoServidor();
    }
  }

  ngOnDestroy() {
    this.subUsuario?.unsubscribe();
    clearInterval(this.intervaloTimer);
    this.lofiAudio.pause();
    if (this.syncPendente && !this.ehModoDemo) {
      clearTimeout(this.timerSync);
      this.enviarParaServidor();
    }
  }

  get textoStatusPersistencia(): string {
    if (this.ehModoDemo) return 'Modo Demo (local)';
    switch (this.statusPersistencia) {
      case 'carregando': return 'Sincronizando…';
      case 'salvando': return 'Salvando…';
      case 'salvo': return 'Salvo no banco ✓';
      case 'erro': return 'Salvo localmente (offline)';
      default: return 'Salvo automaticamente ✓';
    }
  }

  private get storageKey(): string {
    if (this.authService.ehModoDemo) return DEMO_STORAGE_KEY;
    const email = (this.authService.usuarioAtualValor?.email || 'user').toLowerCase();
    return `ep_cache_${email}`;
  }

  private get activeKey(): string {
    if (this.authService.ehModoDemo) return DEMO_ACTIVE_KEY;
    const email = (this.authService.usuarioAtualValor?.email || 'user').toLowerCase();
    return `ep_active_${email}`;
  }

  private salvar(imediato = false) {
    localStorage.setItem(this.storageKey, JSON.stringify(this.espacos));
    if (this.espacoAtivoId !== null) {
      localStorage.setItem(this.activeKey, String(this.espacoAtivoId));
    }

    if (this.ehModoDemo) {
      this.statusPersistencia = 'local';
      return;
    }

    this.statusPersistencia = 'salvando';
    this.syncPendente = true;
    clearTimeout(this.timerSync);

    if (imediato) {
      this.enviarParaServidor();
    } else {
      this.timerSync = setTimeout(() => this.enviarParaServidor(), 450);
    }
  }

  private enviarParaServidor() {
    this.syncPendente = false;
    this.dashboardSync.salvarEspacos(this.espacos).subscribe({
      next: () => {
        this.statusPersistencia = 'salvo';
      },
      error: () => {
        this.statusPersistencia = 'erro';
      }
    });
  }

  private carregarDoServidor() {
    this.statusPersistencia = 'carregando';
    this.dashboardSync.carregarEspacos().subscribe({
      next: (espacosServidor) => {
        if (espacosServidor && espacosServidor.length > 0) {
          this.espacos = espacosServidor;
          localStorage.setItem(this.storageKey, JSON.stringify(this.espacos));
          this.selecionarEspacoInicial();
          this.statusPersistencia = 'salvo';
        } else {
          this.espacos = [];
          this.espacoAtivoId = null;
          this.statusPersistencia = 'salvo';
        }
      },
      error: () => {
        this.carregarDoStorage();
        this.statusPersistencia = 'erro';
      }
    });
  }

  private selecionarEspacoInicial() {
    const savedId = Number(localStorage.getItem(this.activeKey));
    if (savedId && this.espacos.find(e => e.id === savedId)) {
      this.espacoAtivoId = savedId;
    } else if (this.espacos.length > 0) {
      this.espacoAtivoId = this.espacos[0].id;
    } else {
      this.espacoAtivoId = null;
    }
  }

  private carregarDoStorage() {
    try {
      const raw = localStorage.getItem(this.storageKey);
      if (raw) {
        this.espacos = JSON.parse(raw) as EspacoTrabalho[];
      } else if (this.authService.ehModoDemo) {
        this.espacos = criarEspacosDemo();
        this.salvar();
      } else {
        this.espacos = [];
      }
    } catch {
      this.espacos = this.authService.ehModoDemo ? criarEspacosDemo() : [];
    }

    this.selecionarEspacoInicial();
  }

  get espacoAtivo(): EspacoTrabalho | null {
    return this.espacos.find(e => e.id === this.espacoAtivoId) ?? null;
  }

  get ehModoDemo(): boolean {
    return this.authService.ehModoDemo;
  }

  get percentualTarefasConcluidas(): number {
    const total = (this.espacoAtivo?.tarefas.length ?? 0);
    if (total === 0) return 0;
    const feitas = this.espacoAtivo!.tarefas.filter(t => t.concluida).length;
    return Math.round((feitas / total) * 100);
  }

  get palavrasAnotacoes(): number {
    const texto = (this.espacoAtivo?.anotacoes ?? '').trim();
    if (!texto) return 0;
    return texto.split(/\s+/).length;
  }

  resetarDemo() {
    if (!this.authService.ehModoDemo) return;
    this.espacos = criarEspacosDemo();
    this.espacoAtivoId = this.espacos[0]?.id ?? null;
    this.estaRevisando = false;
    this.salvar();
  }

  selecionarEspaco(id: number) {
    this.espacoAtivoId = id;
    this.tituloNovaTarefa = '';
    this.estaRevisando = false;
    localStorage.setItem(this.activeKey, String(id));
  }

  abrirModalEspaco(editId?: number) {
    this.espacoEditandoId = editId ?? null;
    if (editId) {
      const ws = this.espacos.find(e => e.id === editId);
      this.nomeNovoEspaco = ws?.nome ?? '';
    } else {
      this.nomeNovoEspaco = '';
    }
    this.modalEspacoAberto = true;
  }

  fecharModalEspaco() {
    this.modalEspacoAberto = false;
    this.espacoEditandoId = null;
    this.nomeNovoEspaco = '';
  }

  confirmarEspaco() {
    if (!this.nomeNovoEspaco.trim()) return;
    if (this.espacoEditandoId) {
      const ws = this.espacos.find(e => e.id === this.espacoEditandoId);
      if (ws) ws.nome = this.nomeNovoEspaco.trim();
    } else {
      const ws: EspacoTrabalho = {
        id: Date.now(),
        nome: this.nomeNovoEspaco.trim(),
        abaAtiva: 'tarefas',
        tarefas: [],
        anotacoes: '',
        flashcards: []
      };
      this.espacos.push(ws);
      this.selecionarEspaco(ws.id);
    }
    this.salvar();
    this.fecharModalEspaco();
  }

  excluirEspaco(id: number) {
    this.espacos = this.espacos.filter(e => e.id !== id);
    if (this.espacoAtivoId === id) {
      this.espacoAtivoId = this.espacos.length > 0 ? this.espacos[0].id : null;
      if (this.espacoAtivoId) localStorage.setItem(this.activeKey, String(this.espacoAtivoId));
    }
    this.salvar(true);
  }

  definirAba(aba: EspacoTrabalho['abaAtiva']) {
    if (this.espacoAtivo) {
      this.espacoAtivo.abaAtiva = aba;
      this.estaRevisando = false;
      this.salvar();
    }
  }

  adicionarTarefa() {
    const ws = this.espacoAtivo;
    if (!ws || !this.tituloNovaTarefa.trim()) return;
    ws.tarefas.push({ id: Date.now(), titulo: this.tituloNovaTarefa.trim(), concluida: false });
    this.tituloNovaTarefa = '';
    this.salvar();
  }

  alternarTarefa(tarefa: Tarefa) {
    tarefa.concluida = !tarefa.concluida;
    this.salvar();
  }

  excluirTarefa(ws: EspacoTrabalho, tarefa: Tarefa) {
    ws.tarefas = ws.tarefas.filter(t => t.id !== tarefa.id);
    this.salvar();
  }

  iniciarEdicaoTarefa(tarefa: Tarefa) {
    this.tarefaEditandoId = tarefa.id;
    this.tituloTarefaEditando = tarefa.titulo;
  }

  salvarEdicaoTarefa(tarefa: Tarefa) {
    if (this.tituloTarefaEditando.trim()) {
      tarefa.titulo = this.tituloTarefaEditando.trim();
      this.salvar();
    }
    this.cancelarEdicaoTarefa();
  }

  cancelarEdicaoTarefa() {
    this.tarefaEditandoId = null;
    this.tituloTarefaEditando = '';
  }

  aoArrastarInicio(tarefa: Tarefa) {
    this.tarefaArrastadaId = tarefa.id;
  }

  aoArrastarSobre(evento: DragEvent, alvo: Tarefa) {
    evento.preventDefault();
    if (alvo.id !== this.tarefaArrastadaId) {
      this.tarefaAlvoId = alvo.id;
    }
  }

  aoSoltar(alvo: Tarefa) {
    const ws = this.espacoAtivo;
    if (!ws || this.tarefaArrastadaId === null || this.tarefaArrastadaId === alvo.id) {
      this.tarefaArrastadaId = null;
      this.tarefaAlvoId = null;
      return;
    }
    const tarefas = ws.tarefas;
    const deIdx = tarefas.findIndex(t => t.id === this.tarefaArrastadaId);
    const paraIdx   = tarefas.findIndex(t => t.id === alvo.id);
    if (deIdx === -1 || paraIdx === -1) return;

    const movida = tarefas.splice(deIdx, 1)[0];
    tarefas.splice(paraIdx, 0, movida);

    this.tarefaArrastadaId  = null;
    this.tarefaAlvoId = null;
    this.salvar();
  }

  aoArrastarFim() {
    this.tarefaArrastadaId  = null;
    this.tarefaAlvoId = null;
  }

  abrirAnotacoesTarefa(tarefa: Tarefa) {
    this.modalAnotacoesTarefa = { tarefa, anotacoes: tarefa.anotacoes ?? '' };
  }

  salvarAnotacoesTarefa() {
    if (!this.modalAnotacoesTarefa) return;
    this.modalAnotacoesTarefa.tarefa.anotacoes = this.modalAnotacoesTarefa.anotacoes;
    this.salvar();
    this.modalAnotacoesTarefa = null;
  }

  fecharAnotacoesTarefa() {
    this.modalAnotacoesTarefa = null;
  }

  get tarefasPendentes(): Tarefa[] { return this.espacoAtivo?.tarefas.filter(t => !t.concluida) ?? []; }
  get tarefasConcluidas(): Tarefa[]  { return this.espacoAtivo?.tarefas.filter(t => t.concluida) ?? []; }

  get conteudoAnotacoes(): string { return this.espacoAtivo?.anotacoes ?? ''; }
  set conteudoAnotacoes(v: string) {
    if (this.espacoAtivo) { this.espacoAtivo.anotacoes = v; this.salvar(); }
  }

  get todosFlashcards(): Flashcard[] { return this.espacoAtivo?.flashcards ?? []; }
  get flashcardsParaRevisar(): Flashcard[]  {
    const agora = Date.now();
    return this.todosFlashcards.filter(c => c.proximaRevisao <= agora);
  }

  adicionarFlashcard() {
    const ws = this.espacoAtivo;
    if (!ws || !this.novaFrenteCartao.trim() || !this.novoVersoCartao.trim()) return;
    ws.flashcards.push({
      id: Date.now(),
      frente: this.novaFrenteCartao.trim(),
      verso: this.novoVersoCartao.trim(),
      pontuacao: 0,
      proximaRevisao: Date.now()
    });
    this.novaFrenteCartao = '';
    this.novoVersoCartao  = '';
    this.mostrarAddCartao  = false;
    this.salvar();
  }

  excluirFlashcard(cartao: Flashcard) {
    const ws = this.espacoAtivo;
    if (!ws) return;
    ws.flashcards = ws.flashcards.filter(c => c.id !== cartao.id);
    this.salvar();
  }

  iniciarEdicaoFlashcard(cartao: Flashcard) {
    this.cartaoEditandoId   = cartao.id;
    this.frenteCartaoEditando = cartao.frente;
    this.versoCartaoEditando  = cartao.verso;
  }

  salvarEdicaoFlashcard(cartao: Flashcard) {
    if (this.frenteCartaoEditando.trim() && this.versoCartaoEditando.trim()) {
      cartao.frente = this.frenteCartaoEditando.trim();
      cartao.verso  = this.versoCartaoEditando.trim();
      this.salvar();
    }
    this.cancelarEdicaoFlashcard();
  }

  cancelarEdicaoFlashcard() {
    this.cartaoEditandoId = null;
    this.frenteCartaoEditando = '';
    this.versoCartaoEditando  = '';
  }

  iniciarRevisao() {
    const fila = this.flashcardsParaRevisar.length > 0 ? this.flashcardsParaRevisar : [...this.todosFlashcards];
    this.filaRevisao = [...fila];
    this.indiceRevisao = 0;
    this.cartaoVirado   = false;
    this.estaRevisando = this.filaRevisao.length > 0;
  }

  get flashcardAtual(): Flashcard | null {
    return this.filaRevisao[this.indiceRevisao] ?? null;
  }

  virarFlashcard() { this.cartaoVirado = !this.cartaoVirado; }

  avaliarFlashcard(facil: boolean) {
    const cartao = this.flashcardAtual;
    if (!cartao) return;
    if (facil) {
      cartao.pontuacao++;
      const dias = Math.pow(2, cartao.pontuacao);
      cartao.proximaRevisao = Date.now() + dias * 86400000;
    } else {
      cartao.pontuacao = Math.max(0, cartao.pontuacao - 1);
      cartao.proximaRevisao = Date.now() + 600000;
    }
    this.salvar();
    this.cartaoVirado = false;

    if (this.indiceRevisao + 1 < this.filaRevisao.length) {
      setTimeout(() => this.indiceRevisao++, 180);
    } else {
      setTimeout(() => { this.estaRevisando = false; }, 180);
    }
  }

  tempoTotalPomodoro = 25 * 60;
  circunferenciaSvg = 2 * Math.PI * 45;

  get tempoFormatado(): string {
    const m = Math.floor(this.tempoFoco / 60).toString().padStart(2, '0');
    const s = (this.tempoFoco % 60).toString().padStart(2, '0');
    return `${m}:${s}`;
  }

  calcularDashOffset(): number {
    const progressoFeito = (this.tempoTotalPomodoro - this.tempoFoco) / this.tempoTotalPomodoro;
    return this.circunferenciaSvg - (progressoFeito * this.circunferenciaSvg);
  }

  private readonly lofiStreams = [
    'https://ice2.somafm.com/groovesalad-128-mp3',
    'https://stream.nightride.fm/chillsynth.mp3',
    'https://radio.plaza.one/mp3'
  ];
  private indiceStreamLoFi = 0;
  private lofiAudio = this.criarAudioLoFi();
  volumeLoFi = 0.3;
  lofiPausado = false;

  private criarAudioLoFi(): HTMLAudioElement {
    const audio = new Audio(this.lofiStreams[0]);
    audio.preload = 'none';
    audio.addEventListener('error', () => {
      if (this.indiceStreamLoFi + 1 < this.lofiStreams.length) {
        this.indiceStreamLoFi++;
        audio.src = this.lofiStreams[this.indiceStreamLoFi];
        if (this.timerRodando && !this.lofiPausado) {
          audio.play().catch(e => console.error('Falha ao trocar stream Lo-Fi', e));
        }
      }
    });
    return audio;
  }

  alternarTimer() {
    if (this.timerRodando) {
      clearInterval(this.intervaloTimer);
      this.timerRodando = false;
      this.lofiAudio.pause();
    } else {
      this.timerRodando = true;
      this.lofiAudio.volume = this.volumeLoFi;
      
      if (!this.lofiPausado) {
        this.lofiAudio.play().catch(e => console.error('Reprodução automática bloqueada', e));
      }

      this.intervaloTimer = setInterval(() => {
        if (this.tempoFoco > 0) { this.tempoFoco--; }
        else {
          this.alternarTimer();
          this.tempoFoco = 25 * 60;
          alert('⏰ Pomodoro finalizado! Hora de descansar.');
        }
      }, 1000);
    }
  }

  reiniciarTimer() {
    if (this.timerRodando) {
      clearInterval(this.intervaloTimer);
      this.timerRodando = false;
      this.lofiAudio.pause();
      this.lofiPausado = false;
    }
    this.tempoFoco = 25 * 60;
  }

  alternarLoFi() {
    if (this.lofiPausado) {
      this.lofiAudio.play().catch(e => console.error(e));
      this.lofiPausado = false;
    } else {
      this.lofiAudio.pause();
      this.lofiPausado = true;
    }
  }

  alterarVolumeLoFi(evento: Event) {
    const input = evento.target as HTMLInputElement;
    this.volumeLoFi = parseFloat(input.value);
    this.lofiAudio.volume = this.volumeLoFi;
  }
}
