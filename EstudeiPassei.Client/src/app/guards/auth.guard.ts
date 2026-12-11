import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router } from '@angular/router';
import { Observable, catchError, map, of } from 'rxjs';
import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean | Observable<boolean> {
    const usuarioAtual = this.authService.usuarioAtualValor;
    if (!usuarioAtual) {
      this.router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
      return false;
    }

    if (this.authService.ehModoDemo) {
      return true;
    }

    if (!this.authService.tokenExpirado(usuarioAtual.token)) {
      return true;
    }

    return this.authService.renovarSessao().pipe(
      map(() => true),
      catchError(() => {
        this.authService.limparSessaoLocal();
        this.router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
        return of(false);
      })
    );
  }
}
