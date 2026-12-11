import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-trocar-senha',
  imports: [CommonModule, FormsModule],
  templateUrl: './trocar-senha.html',
  styleUrl: './trocar-senha.css'
})
export class TrocarSenhaComponent {
  senhaAtual = '';
  senhaNova = '';
  confirmarSenha = '';
  erroSenha = '';
  sucessoSenha = '';

  @Output() fechar = new EventEmitter<void>();

  constructor(private authService: AuthService) {}

  fecharModal() {
    this.fechar.emit();
  }

  enviarTrocaSenha() {
    this.erroSenha = '';
    this.sucessoSenha = '';

    if (this.senhaNova !== this.confirmarSenha) {
      this.erroSenha = 'As senhas novas não coincidem.';
      return;
    }
    
    if (this.senhaNova.length < 6) {
      this.erroSenha = 'A nova senha deve ter pelo menos 6 caracteres.';
      return;
    }

    this.authService.trocarSenha({ senhaAtual: this.senhaAtual, novaSenha: this.senhaNova }).subscribe({
      next: () => {
        this.sucessoSenha = 'Senha alterada com sucesso!';
        setTimeout(() => this.fecharModal(), 1500);
      },
      error: (err) => {
        this.erroSenha = err?.error?.mensagem || 'Erro ao trocar a senha. Verifique a senha atual.';
      }
    });
  }
}
