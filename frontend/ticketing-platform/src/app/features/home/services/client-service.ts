import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ClientModel } from '../models/client.model';

@Injectable({
  providedIn: 'root'
})
export class ClientService {
  private readonly httpClient: HttpClient= inject(HttpClient);
  private readonly url = 'https://localhost:7105';

  getClients() : Observable<ClientModel[]>{
    return this.httpClient.get<ClientModel[]>(`${this.url}/clients`);
  }

  deleteClient(clientId: string) : Observable<any> {
    return this.httpClient.delete(`${this.url}/client/${clientId}`);
  }

}
