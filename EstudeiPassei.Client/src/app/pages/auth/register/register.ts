import { Component } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../services/auth.service';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../../components/layout/header/header';
import { FooterComponent } from '../../../components/layout/footer/footer';

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$/;

@Component({
  selector: 'app-register',
  imports: [RouterLink, ReactiveFormsModule, CommonModule, HeaderComponent, FooterComponent],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class RegisterComponent {
  formularioCadastro: FormGroup;
  mensagemErro: string = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.formularioCadastro = this.fb.group({
      nome: ['', Validators.required],
      email: ['', [Validators.required, Validators.pattern(EMAIL_PATTERN)]],
      senha: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  enviar() {
    if (this.formularioCadastro.valid) {
      this.mensagemErro = '';
      this.authService.registrar(this.formularioCadastro.value).subscribe({
        next: () => {
          this.router.navigate(['/painel']);
        },
        error: (err) => {
          this.mensagemErro = err.error?.mensagem || 'Falha no cadastro';
        }
      });
    } else {
      this.formularioCadastro.markAllAsTouched();
    }
  }
}
