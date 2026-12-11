import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { HeaderComponent } from '../../../components/layout/header/header';
import { FooterComponent } from '../../../components/layout/footer/footer';
import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-esqueci-senha',
  imports: [RouterLink, ReactiveFormsModule, CommonModule, HeaderComponent, FooterComponent],
  templateUrl: './esqueci-senha.html',
  styleUrl: './esqueci-senha.css'
})
export class EsqueciSenhaComponent {
  formularioEsqueci: FormGroup;
  mensagemSucesso: string = '';
  mensagemErro: string = '';
  carregando = false;

  constructor(
    private fb: FormBuilder,
    private http: HttpClient
  ) {
    this.formularioEsqueci = this.fb.group({
      email: ['', [Validators.required, Validators.email]]
    });
  }

  enviar() {
    this.mensagemSucesso = '';
    this.mensagemErro = '';

    if (this.formularioEsqueci.invalid) {
      this.formularioEsqueci.markAllAsTouched();
      return;
    }

    this.carregando = true;

    this.http.post(`${environment.apiUrl}/auth/esqueci-senha`, {
      email: this.formularioEsqueci.value.email
    }).subscribe({
      next: (res: any) => {
        this.mensagemSucesso = res.mensagem || 'Link de recuperação enviado com sucesso. Verifique seu e-mail.';
        this.formularioEsqueci.reset();
        this.carregando = false;
      },
      error: (err) => {
        this.mensagemErro = err?.error?.mensagem || 'Falha ao processar solicitação.';
        this.carregando = false;
      }
    });
  }
}
