import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TechnicalModel } from '../models/technical.model';
import { CreateTechnicalRequest } from '../models/createTechnical.request';
@Injectable({
  providedIn: 'root'
})
export class TechnicalService {
  private readonly httpClient = inject(HttpClient);
  private readonly url = 'https://localhost:7105';


  getTechnicians() : Observable<TechnicalModel[]>{
    return this.httpClient.get<TechnicalModel[]>(`${this.url}/technicians`);
  }

  createTechnical(request: CreateTechnicalRequest) : Observable<any> {
    return this.httpClient.post(`${this.url}/technical/register`, request);
  }

  deleteTechnical(technicalId: string)  : Observable<any>{
    return this.httpClient.delete(`${this.url}/technical/${technicalId}`);
  }

}
