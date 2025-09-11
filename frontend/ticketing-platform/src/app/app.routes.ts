import { Routes } from '@angular/router';
import { AuthPage } from './features/auth/auth-page/auth-page';
import { HomePage } from './features/home/home-page/home-page';
import { authGuard } from '../core/auth.guard';
import { loginGuard } from '../core/login.guard';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'auth',
        pathMatch: 'full'
    },
    {
        path: 'auth',
        component: AuthPage,
        canActivate: [loginGuard]
    },
    {
        path: 'home',
        component: HomePage,
        canActivate: [authGuard], 
        children: [
            
        ]
    }
];
