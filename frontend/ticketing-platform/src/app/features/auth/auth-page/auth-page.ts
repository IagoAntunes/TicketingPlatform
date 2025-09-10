import { Component, inject } from '@angular/core';
import { LoginComponent } from "../components/login-component/login-component";
import { RegisterComponent } from "../components/register-component/register-component";
import { Toast, ToastModule } from "primeng/toast";
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-auth-page',
  imports: [LoginComponent, RegisterComponent, ToastModule],
  templateUrl: './auth-page.html',
  styleUrl: './auth-page.scss'
})
export class AuthPage {
  protected isLogin: boolean = true;


  toggleForm() {
    this.isLogin = !this.isLogin;
  }


}
