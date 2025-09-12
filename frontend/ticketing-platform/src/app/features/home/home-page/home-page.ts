import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ToastModule } from "primeng/toast";
import { JwtService } from '../../../../core/services/jwt.service.ts';
import { PopoverModule } from 'primeng/popover';

interface MenuItem {
  label: string;
  routerLink: string;
  roles: string[];
  icon?: string;
}

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    ToastModule,
    PopoverModule
],
  templateUrl: './home-page.html',
  styleUrl: './home-page.scss'
})
export class HomePage {
  private readonly _jwtService = inject(JwtService);
  private readonly _router = inject(Router);
  protected isDialogMenuVisible = false;

  allMenuItems: MenuItem[] = [
    { label: 'Chamados', routerLink: '/home/tickets', roles: ['ADMIN','TECHNICAL','CLIENT'], icon: 'ic_tickets.svg' },
    { label: 'Criar chamado', routerLink: '/home/create-ticket', roles: ['ADMIN','CLIENT'], icon: 'ic_new_ticket.svg' },
    { label: 'Técnicos', routerLink: '/home/technicians', roles: ['ADMIN'], icon: 'ic_technicians.svg' },
    { label: 'Clientes', routerLink: '/home/clients', roles: ['ADMIN'], icon: 'ic_clients.svg' },
    { label: 'Serviços', routerLink: '/home/services', roles: ['ADMIN'], icon: 'ic_service.svg' },
  ];

  protected userEmail: string | null = null;
  protected userRole: string | null = null;

  protected menuItems: MenuItem[] = [];

  constructor() {
    this.userRole = this._jwtService.getUserRole();
    this.userEmail = this._jwtService.getUserEmail();

    if (this.userRole) {
      this.menuItems = this.allMenuItems.filter(item => item.roles.includes(this.userRole!));
    }
  }

  protected onLogout() : void{
    this._jwtService.clearToken();
    this._router.navigate(['/auth']);
  }

}