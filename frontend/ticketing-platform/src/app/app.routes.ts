import { Routes } from '@angular/router';
import { AuthPage } from './features/auth/auth-page/auth-page';
import { HomePage } from './features/home/home-page/home-page';
import { authGuard } from '../core/auth.guard';
import { loginGuard } from '../core/login.guard';
import { TicketsComponent } from './features/home/components/tickets-component/tickets-component';
import { CreateTicketComponent } from './features/home/components/create-ticket-component/create-ticket-component';
import { TechniciansComponent } from './features/home/components/technicians-component/technicians-component';
import { ClientsComponent } from './features/home/components/clients-component/clients-component';
import { ServicesComponent } from './features/home/components/services-component/services-component';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'home',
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
            { path: '', redirectTo: 'tickets', pathMatch: 'full' }, 
            { path: 'tickets', component: TicketsComponent },
            { path: 'create-ticket', component: CreateTicketComponent },
            { path: 'technicians', component: TechniciansComponent },
            { path: 'clients', component: ClientsComponent },
            { path: 'services', component: ServicesComponent },
        ]
    }
];
