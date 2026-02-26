import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/home/home.component').then(m => m.HomeComponent)
  },
  {
    path: 'auth',
    canActivate: [guestGuard],
    children: [
      {
        path: 'login',
        loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent)
      },
      {
        path: 'register',
        loadComponent: () => import('./features/auth/register/register.component').then(m => m.RegisterComponent)
      },
      { path: '', redirectTo: 'login', pathMatch: 'full' }
    ]
  },
  {
    path: 'races',
    children: [
      {
        path: '',
        loadComponent: () => import('./features/races/race-list/race-list.component').then(m => m.RaceListComponent)
      },
      {
        path: ':id',
        loadComponent: () => import('./features/races/race-detail/race-detail.component').then(m => m.RaceDetailComponent)
      }
    ]
  },
  {
    path: 'bets',
    canActivate: [authGuard],
    children: [
      {
        path: '',
        loadComponent: () => import('./features/bets/bet-list/bet-list.component').then(m => m.BetListComponent)
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
