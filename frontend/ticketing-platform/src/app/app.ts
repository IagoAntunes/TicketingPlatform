import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { AuthPage } from "./features/auth/auth-page/auth-page";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ButtonModule, AuthPage],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
}
