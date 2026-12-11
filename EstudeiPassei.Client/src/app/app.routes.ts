import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home';
import { LoginComponent } from './pages/auth/login/login';
import { RegisterComponent } from './pages/auth/register/register';
import { EsqueciSenhaComponent } from './pages/auth/esqueci-senha/esqueci-senha';
import { RedefinirSenhaComponent } from './pages/auth/redefinir-senha/redefinir-senha';
import { DashboardComponent } from './pages/dashboard/dashboard';
import { NotFound } from './pages/not-found/not-found';
import { AuthGuard } from './guards/auth.guard';

export const routes: Routes = [
    { path: '', component: HomeComponent },
    { path: 'login', component: LoginComponent },
    { path: 'cadastro', component: RegisterComponent },
    { path: 'esqueci-senha', component: EsqueciSenhaComponent },
    { path: 'redefinir-senha', component: RedefinirSenhaComponent },
    { path: 'painel', component: DashboardComponent, canActivate: [AuthGuard] },
    { path: '**', component: NotFound }
];
