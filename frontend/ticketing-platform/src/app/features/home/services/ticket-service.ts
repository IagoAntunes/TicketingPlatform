import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TicketModel } from '../models/ticket.model';

@Injectable({
  providedIn: 'root'
})
export class TicketService {
  private readonly service = inject(HttpClient);
  private readonly url = 'https://localhost:7105';

  getTickets() : Observable<TicketModel[]>{
    return this.service.get<TicketModel[]>(`${this.url}/api/Ticket`);
  }

}
