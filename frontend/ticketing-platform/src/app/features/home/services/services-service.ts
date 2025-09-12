import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ServiceModel } from '../models/service.model';
import { CreateServiceRequest } from '../models/createService.request';

@Injectable({
  providedIn: 'root'
})
export class ServicesService {
  private readonly _httpClient: HttpClient = inject(HttpClient);
  private readonly _url = 'https://localhost:7105';


  createService(request:CreateServiceRequest):Observable<any>{
    return this._httpClient.post<any>(`${this._url}/api/ServiceCategory`, request);
  }
  getServices():Observable<ServiceModel[]>{
    return this._httpClient.get<ServiceModel[]>(`${this._url}/api/ServiceCategory`);
  }

  changeStatus(serviceId:string): Observable<any> {
    return this._httpClient.post<any>(`${this._url}/changeStatus/${serviceId}`, null);
  }

}
