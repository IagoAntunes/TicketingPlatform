import { Component, inject } from '@angular/core';
import { TableModule } from 'primeng/table';
import { TicketModel } from '../../models/ticket.model';
import { CurrencyPipe, DatePipe, NgClass } from '@angular/common';
import { TicketService } from '../../services/ticket-service';
import { ButtonModule } from "primeng/button";
import { JwtService } from '../../../../../core/services/jwt.service.ts';
import { tick } from '@angular/core/testing';
import { UpdateTicketStatusRequest } from '../../models/updateTicketStatus.request';
import { NotificationService } from '../../../../../core/services/notificationService';

@Component({
  selector: 'app-tickets-component',
  imports: [TableModule, DatePipe, CurrencyPipe, NgClass, ButtonModule],
  templateUrl: './tickets-component.html',
  styleUrl: './tickets-component.scss'
})
export class TicketsComponent {
  private readonly _ticketService = inject(TicketService);
  private readonly _jwtService = inject(JwtService);
  private readonly _notificationService = inject(NotificationService);
  protected isEditing: boolean = false;
  protected selectedTicket!: TicketModel | null;

  protected tickets: TicketModel[] = []
  private userRole: string | null = null;


  get isTechnical(): boolean{
    return this.userRole === 'TECHNICAL';
  }

  constructor(){
    this.userRole = this._jwtService.getUserRole();
  }

  get inProgressTickets(): TicketModel[] {
    return this.tickets.filter(ticket => ticket.status === 'IN_PROGRESS');
  }

  get openTickets(): TicketModel[] {
    return this.tickets.filter(ticket => ticket.status === 'OPEN');
  }

  get closedTickets(): TicketModel[] {
    return this.tickets.filter(ticket => ticket.status === 'CLOSED');
  }

  ngOnInit(): void {
    this._getTickets();
  }

  private _getTickets(){
    this._ticketService.getTickets().subscribe(
      {
        next: (tickets) => {
          this.tickets = tickets;
        },
        error: (err) => {
          console.log("Erro")
        }
      }
    );
  }

  protected updateTicketStatus(ticket:TicketModel){
    var request:UpdateTicketStatusRequest ={
      ticketId: ticket.id,
      status: ticket.status
    }
    var newStatus = '';
    if(ticket.status === 'OPEN'){
      newStatus = 'IN_PROGRESS';
    }else if(ticket.status === 'IN_PROGRESS'){
      newStatus = 'CLOSED';
    }
    request.status = newStatus;
    this._ticketService.updateTicketStatus(request).subscribe({
      next:(res) => {
        this._notificationService.success("Status atualizado com sucesso!");
        this._getTickets();  
      },
      error:(err) => {
        this._notificationService.error("Erro ao atualizar status do ticket.");
      }
    });
  }

  protected onEditTicket(ticket:TicketModel) : void{
    this.isEditing = true;
    this.selectedTicket = ticket;
  }

  protected onBackToList() : void{
    this.isEditing = false;
    this.selectedTicket = null;
  }


}
