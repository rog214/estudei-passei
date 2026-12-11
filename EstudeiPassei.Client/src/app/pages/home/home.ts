import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../components/layout/header/header';
import { FooterComponent } from '../../components/layout/footer/footer';
import { AuthService, AuthResposta } from '../../services/auth.service';
import { Observable } from 'rxjs';
import { IconComponent } from '../../components/ui/icon/icon.component';

@Component({
  selector: 'app-home',
  imports: [RouterLink, HeaderComponent, FooterComponent, CommonModule, IconComponent],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class HomeComponent {
  usuarioAtual$: Observable<AuthResposta | null>;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {
    this.usuarioAtual$ = this.authService.usuarioAtual$;
  }

  entrarModoDemo() {
    this.authService.entrarModoDemo();
    this.router.navigate(['/painel']);
  }
}
