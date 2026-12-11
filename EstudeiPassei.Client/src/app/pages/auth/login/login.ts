import { Component } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../services/auth.service';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../../components/layout/header/header';
import { FooterComponent } from '../../../components/layout/footer/footer';

@Component({
  selector: 'app-login',
  imports: [RouterLink, ReactiveFormsModule, CommonModule, HeaderComponent, FooterComponent],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class LoginComponent {
  formularioLogin: FormGroup;
  mensagemErro: string = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.formularioLogin = this.fb.group({
      email: ['', [Validators.required, Validators.pattern(/^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$/)]],
      senha: ['', Validators.required]
    });
  }

  enviar() {
    if (this.formularioLogin.valid) {
      this.authService.entrar(this.formularioLogin.value).subscribe({
        next: () => {
          this.router.navigate(['/painel']);
        },
        error: (err) => {
          this.mensagemErro = err.status === 401 ? 'Usuário ou senha incorretos' : 'Erro de conexão com o servidor';
        }
      });
    } else {
      this.formularioLogin.markAllAsTouched();
      this.mensagemErro = 'Preencha os campos corretamente (e-mail válido).';
    }
  }

  entrarModoDemo() {
    this.authService.entrarModoDemo();
    this.router.navigate(['/painel']);
  }
}
