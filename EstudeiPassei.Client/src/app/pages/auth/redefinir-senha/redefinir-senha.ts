import { Component, OnInit } from '@angular/core';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { HeaderComponent } from '../../../components/layout/header/header';
import { FooterComponent } from '../../../components/layout/footer/footer';
import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-redefinir-senha',
  imports: [RouterLink, ReactiveFormsModule, CommonModule, HeaderComponent, FooterComponent],
  templateUrl: './redefinir-senha.html',
  styleUrl: './redefinir-senha.css'
})
export class RedefinirSenhaComponent implements OnInit {
  formularioRedefinir: FormGroup;
  mensagemErro: string = '';
  mensagemSucesso: string = '';
  carregando = false;
  contextoEmail: string = '';
  contextoToken: string = '';

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.formularioRedefinir = this.fb.group({
      senha: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  ngOnInit() {
    this.contextoEmail = this.route.snapshot.queryParams['email'] || '';
    this.contextoToken = this.route.snapshot.queryParams['token'] || '';

    if (!this.contextoEmail || !this.contextoToken) {
      this.mensagemErro = "Link de recuperação inválido ou malformado. Solicite um novo e-mail.";
    }
  }

  enviar() {
    if (this.formularioRedefinir.invalid || !this.contextoEmail || !this.contextoToken) {
      this.formularioRedefinir.markAllAsTouched();
      return;
    }

    this.carregando = true;
    this.mensagemErro = '';
    const novaSenha = this.formularioRedefinir.value.senha;

    this.http.post(`${environment.apiUrl}/auth/redefinir-senha`, {
      email: this.contextoEmail,
      token: this.contextoToken,
      novaSenha: novaSenha
    }).subscribe({
      next: (res: any) => {
        this.mensagemSucesso = res.mensagem || 'Senha redefinida com sucesso!';
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 3000);
      },
      error: (err) => {
        this.mensagemErro = err?.error?.mensagem || 'Falha ao redefinir a senha (o token pode ter expirado).';
        this.carregando = false;
      }
    });
  }
}
