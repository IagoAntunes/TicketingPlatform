import { Component, EventEmitter, inject, NgModule, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { Button, ButtonModule } from "primeng/button";
import { AuthService } from '../../services/auth-service';
import { ToastModule } from 'primeng/toast';
import { NotificationService } from '../../../../../core/services/notificationService';
import { MessageService } from 'primeng/api';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login-component',
  imports: [FormsModule, InputTextModule, ButtonModule, ToastModule],
  templateUrl: './login-component.html',
  styleUrl: './login-component.scss'
})
export class LoginComponent {
  protected email: string | undefined;
  protected password: string | undefined;
  protected isLoading: boolean = false;

  private readonly authService = inject(AuthService);
  private readonly _notificationService = inject(NotificationService);
  private readonly router = inject(Router);
  
  @Output() onChangedToCreateAccount = new EventEmitter<void>();

  onSubmit(): void{
    this.isLoading = true;
    var request = {
      email: this.email!,
      password: this.password!
    }
    this.authService.login(request).subscribe({
      next: (response) => {
        this.authService.saveToken(response.token);
        this._notificationService.success('Login realizado com sucesso!');
        this.router.navigate(['/home']);
        console.log('Login successful!', response);
      },
      error: (error) => {
        this._notificationService.error('Erro ao realizar login!');
        console.error('There was an error!', error);
      }
    });
    this.isLoading = false;
  }

  onChangeToCreateAccount() : void{
    this.onChangedToCreateAccount.emit();
  }

}
