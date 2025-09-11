import { Component, inject } from '@angular/core';
import { TableModule } from 'primeng/table';
import { TicketModel } from '../../models/ticket.model';
import { CurrencyPipe, DatePipe, NgClass } from '@angular/common';
import { TicketService } from '../../services/ticket-service';
import { Button, ButtonModule } from "primeng/button";

@Component({
  selector: 'app-tickets-component',
  imports: [TableModule, DatePipe, CurrencyPipe, NgClass, ButtonModule],
  templateUrl: './tickets-component.html',
  styleUrl: './tickets-component.scss'
})
export class TicketsComponent {
  private readonly _ticketService = inject(TicketService);
  protected isEditing: boolean = false;
  protected selectedTicket!: TicketModel | null;

  protected tickets: TicketModel[] = []

  ngOnInit(): void {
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

  onEditTicket(ticket:TicketModel) : void{
    this.isEditing = true;
    this.selectedTicket = ticket;
  }

  onBackToList() : void{
    this.isEditing = false;
    this.selectedTicket = null;
  }


}
