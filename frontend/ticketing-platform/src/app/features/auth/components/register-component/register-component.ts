import { Component, EventEmitter, inject, NgModule, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { AuthService } from '../../services/auth-service';
import { ToastModule } from 'primeng/toast';
import { NotificationService } from '../../../../../core/services/notificationService';

@Component({
  selector: 'app-register-component',
  imports: [FormsModule, InputTextModule, ButtonModule, ToastModule],
  templateUrl: './register-component.html',
  styleUrl: './register-component.scss'
})
export class RegisterComponent {
  protected name:string | undefined;
  protected email:string | undefined;
  protected password:string | undefined;
  protected isLoading: boolean = false;

  @Output() onChangedToLogin = new EventEmitter<void>();
  private authService = inject(AuthService);
  private readonly _notificationService = inject(NotificationService);


  onSubmit() : void{
    this.isLoading = true;
    var request = {
      name: this.name!,
      email: this.email!,
      password: this.password!,
      role: 'CLIENT',
    };
    this.authService.register(request).subscribe({
      next: (response) => {
        this._notificationService.success('Conta criada com sucesso!');
        this.onChangeToLogin();
      },
      error: (error) => {
        this._notificationService.error('Erro ao criar conta!');
      }
    });
    this.isLoading = false;
  }

  onChangeToLogin() : void{
    this.onChangedToLogin.emit();
  }

}
