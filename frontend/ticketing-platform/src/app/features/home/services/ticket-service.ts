import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TicketModel } from '../models/ticket.model';
import { CreateTicketRequest } from '../models/createTicket.request';
import { UpdateTicketStatusRequest } from '../models/updateTicketStatus.request';

@Injectable({
  providedIn: 'root'
})
export class TicketService {
  private readonly service = inject(HttpClient);
  private readonly url = 'https://localhost:7105';

  getTickets() : Observable<TicketModel[]>{
    return this.service.get<TicketModel[]>(`${this.url}/api/Ticket`);
  }

  createTicket(request:CreateTicketRequest) : Observable<any>{
    return this.service.post(`${this.url}/api/Ticket`, request);
  }

  updateTicketStatus(request:UpdateTicketStatusRequest) : Observable<any>{
    return this.service.post(`${this.url}/updateStatus`, request);
  }

}
