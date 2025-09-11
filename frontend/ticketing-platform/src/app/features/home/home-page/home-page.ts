import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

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
    RouterLinkActive
  ],
  templateUrl: './home-page.html',
  styleUrl: './home-page.scss'
})
export class HomePage {
  allMenuItems: MenuItem[] = [
    { label: 'Chamados', routerLink: '/home/tickets', roles: ['ADMIN', 'CLIENT'], icon: 'ic_tickets.svg' },
    { label: 'Técnicos', routerLink: '/home/technicians', roles: ['ADMIN', 'CLIENT'], icon: 'ic_technicians.svg' },
  ];

  menuItems: MenuItem[] = [];

  constructor() {
    const userRole = 'ADMIN';

    this.menuItems = this.allMenuItems.filter(item => item.roles.includes(userRole));
  }
}