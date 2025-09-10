import { inject, Injectable } from '@angular/core';
import { RegisterRequest } from '../models/registerRequest';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { LoginRequest } from '../models/loginRequest';
import { LoginResponse } from '../models/loginResponse';


@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly url = 'https://localhost:7105';
  
  register(request:RegisterRequest) : Observable<any>{
    return this.http.post(`${this.url}/register`, request);
  }

  login(request:LoginRequest) : Observable<LoginResponse>{
    return this.http.post<LoginResponse>(`${this.url}/login`, request);
  }

  saveToken(token:string) : void{
    localStorage.setItem('token', token);
  }

}
