import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, finalize, shareReplay, tap } from 'rxjs';
import { environment } from '../../environments/environment';

export interface AuthResposta {
  token: string;
  nome: string;
  email: string;
  modoDemo?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/auth`;

  private usuarioAtualSubject = new BehaviorSubject<AuthResposta | null>(null);
  public usuarioAtual$ = this.usuarioAtualSubject.asObservable();
  private refreshEmAndamento$: Observable<AuthResposta> | null = null;

  constructor(private http: HttpClient) {
    const usuarioArmazenado = localStorage.getItem('usuarioAtual');
    if (usuarioArmazenado) {
      try {
        this.usuarioAtualSubject.next(JSON.parse(usuarioArmazenado));
      } catch {
        localStorage.removeItem('usuarioAtual');
      }
    }
  }

  public get usuarioAtualValor(): AuthResposta | null {
    return this.usuarioAtualSubject.value;
  }

  public get ehModoDemo(): boolean {
    return !!this.usuarioAtualSubject.value?.modoDemo;
  }

  public tokenExpirado(token?: string | null): boolean {
    if (!token) return true;
    try {
      const partes = token.split('.');
      if (partes.length !== 3) return true;
      const base64 = partes[1].replace(/-/g, '+').replace(/_/g, '/');
      const payloadJson = atob(base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), '='));
      const payload = JSON.parse(payloadJson);
      if (typeof payload.exp !== 'number') return true;
      return payload.exp * 1000 <= Date.now() + 10_000;
    } catch {
      return true;
    }
  }

  entrar(credenciais: { email: string; senha: string }): Observable<AuthResposta> {
    const dados = { email: credenciais.email, senha: credenciais.senha };
    return this.http.post<AuthResposta>(`${this.apiUrl}/login`, dados, { withCredentials: true })
      .pipe(tap(usuario => {
        localStorage.setItem('usuarioAtual', JSON.stringify(usuario));
        this.usuarioAtualSubject.next(usuario);
      }));
  }

  entrarModoDemo(): void {
    const usuarioDemo: AuthResposta = {
      token: 'demo-token',
      nome: 'Visitante Demo',
      email: 'demo@estudeipassei.app',
      modoDemo: true
    };
    localStorage.setItem('usuarioAtual', JSON.stringify(usuarioDemo));
    this.usuarioAtualSubject.next(usuarioDemo);
  }

  registrar(dadosUsuario: { nome: string; email: string; senha: string }): Observable<AuthResposta> {
    const dados = {
      nome: dadosUsuario.nome.trim(),
      email: dadosUsuario.email.trim().toLowerCase(),
      senha: dadosUsuario.senha
    };
    return this.http.post<AuthResposta>(`${this.apiUrl}/registrar`, dados, { withCredentials: true })
      .pipe(tap(usuario => {
        localStorage.setItem('usuarioAtual', JSON.stringify(usuario));
        this.usuarioAtualSubject.next(usuario);
      }));
  }

  renovarSessao(): Observable<AuthResposta> {
    if (!this.refreshEmAndamento$) {
      this.refreshEmAndamento$ = this.http
        .post<AuthResposta>(`${this.apiUrl}/refresh`, {}, { withCredentials: true })
        .pipe(
          tap(usuario => {
            localStorage.setItem('usuarioAtual', JSON.stringify(usuario));
            this.usuarioAtualSubject.next(usuario);
          }),
          finalize(() => {
            this.refreshEmAndamento$ = null;
          }),
          shareReplay(1)
        );
    }
    return this.refreshEmAndamento$;
  }

  limparSessaoLocal(): void {
    localStorage.removeItem('usuarioAtual');
    this.usuarioAtualSubject.next(null);
  }

  sair(): void {
    const eraDemo = this.ehModoDemo;
    this.limparSessaoLocal();
    if (!eraDemo) {
      this.http.post(`${this.apiUrl}/logout`, {}, { withCredentials: true }).subscribe({
        error: () => undefined
      });
    }
  }

  trocarSenha(senhas: { senhaAtual: string; novaSenha: string }): Observable<any> {
    return this.http.put(`${this.apiUrl}/trocar-senha`, senhas, { withCredentials: true });
  }
}
