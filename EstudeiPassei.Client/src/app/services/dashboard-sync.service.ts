import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { EspacoTrabalho } from '../pages/dashboard/dashboard';

@Injectable({
  providedIn: 'root'
})
export class DashboardSyncService {
  private readonly apiUrl = `${environment.apiUrl}/dashboard/espacos`;

  constructor(private http: HttpClient) {}

  carregarEspacos(): Observable<EspacoTrabalho[]> {
    return this.http.get<EspacoTrabalho[]>(this.apiUrl);
  }

  salvarEspacos(espacos: EspacoTrabalho[]): Observable<{ salvo: boolean; quantidade: number }> {
    return this.http.put<{ salvo: boolean; quantidade: number }>(this.apiUrl, espacos);
  }
}
