import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { environment } from '../../environments/environment';

const ROTAS_SEM_REFRESH = ['/auth/login', '/auth/registrar', '/auth/refresh', '/auth/logout', '/auth/esqueci-senha', '/auth/redefinir-senha'];

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const usuarioAtual = authService.usuarioAtualValor;
  const isApiUrl = req.url.startsWith(environment.apiUrl);

  let requisicao = req;
  if (isApiUrl && usuarioAtual?.token && !authService.ehModoDemo) {
    requisicao = req.clone({
      headers: req.headers.set('Authorization', `Bearer ${usuarioAtual.token}`)
    });
  }

  return next(requisicao).pipe(
    catchError((erro: HttpErrorResponse) => {
      const rotaSemRefresh = ROTAS_SEM_REFRESH.some(r => req.url.includes(r));

      if (erro.status === 401 && isApiUrl && !rotaSemRefresh && !authService.ehModoDemo) {
        return authService.renovarSessao().pipe(
          switchMap((novaSessao) => {
            const retentativa = req.clone({
              headers: req.headers.set('Authorization', `Bearer ${novaSessao.token}`)
            });
            return next(retentativa);
          }),
          catchError((erroRefresh) => {
            authService.limparSessaoLocal();
            router.navigate(['/login']);
            return throwError(() => erroRefresh);
          })
        );
      }

      return throwError(() => erro);
    })
  );
};
