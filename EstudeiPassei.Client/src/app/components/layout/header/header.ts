import { Component, OnInit, OnDestroy, HostListener } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../services/auth.service';
import { Subscription } from 'rxjs';
import { TrocarSenhaComponent } from '../../auth/trocar-senha/trocar-senha';
import { IconComponent } from '../../ui/icon/icon.component';

@Component({
  selector: 'app-header',
  imports: [RouterLink, CommonModule, FormsModule, TrocarSenhaComponent, IconComponent],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class HeaderComponent implements OnInit, OnDestroy {
  nomeUsuarioAtual: string = '';
  emailUsuarioAtual: string = '';
  inicialUsuario: string = '?';
  estaLogado: boolean = false;
  ehModoDemo: boolean = false;
  temaEscuro: boolean = false;

  menuPerfilAberto = false;

  mudandoSenha = false;

  private inscricao!: Subscription;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    const temaSalvo = localStorage.getItem('ep_tema') ?? 'light';
    this.temaEscuro = temaSalvo === 'dark';
    document.documentElement.setAttribute('data-theme', temaSalvo);

    this.inscricao = this.authService.usuarioAtual$.subscribe(usuario => {
      this.estaLogado = !!usuario;
      this.ehModoDemo = !!usuario?.modoDemo;
      if (usuario) {
        let nome = usuario.nome || '';
        const email = usuario.email || '';

        if (!nome && email) {
          nome = email.split('@')[0];
        }

        this.nomeUsuarioAtual = nome;
        this.emailUsuarioAtual = email;
        this.inicialUsuario = nome ? nome.charAt(0).toUpperCase() : '?';
      } else {
        this.nomeUsuarioAtual  = '';
        this.emailUsuarioAtual = '';
        this.inicialUsuario      = '?';
      }
    });
  }

  ngOnDestroy() {
    this.inscricao?.unsubscribe();
  }

  @HostListener('document:click')
  aoClicarNoDocumento() {
    this.menuPerfilAberto = false;
  }

  alternarMenuPerfil() {
    this.menuPerfilAberto = !this.menuPerfilAberto;
  }

  alternarTema() {
    this.temaEscuro = !this.temaEscuro;
    const tema = this.temaEscuro ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', tema);
    localStorage.setItem('ep_tema', tema);
  }

  sair() {
    this.menuPerfilAberto = false;
    this.authService.sair();
    this.router.navigate(['/']);
  }

  abrirTrocaSenha() {
    this.menuPerfilAberto = false;
    this.mudandoSenha = true;
  }

  fecharTrocaSenha() {
    this.mudandoSenha = false;
  }

  get estaNaRotaPainel(): boolean {
    return this.router.url.startsWith('/painel');
  }

  get estaNaRotaAutenticacao(): boolean {
    return this.router.url === '/login' || this.router.url === '/cadastro' || this.router.url === '/esqueci-senha';
  }
}
