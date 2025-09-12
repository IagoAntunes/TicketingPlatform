import { CommonModule, SlicePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { TableModule } from 'primeng/table';
import { ClientModel } from '../../models/client.model';
import { ClientService } from '../../services/client-service';
import { NotificationService } from '../../../../../core/services/notificationService';

@Component({
  selector: 'app-clients-component',
  imports: [TableModule, ButtonModule, FormsModule, InputTextModule, CommonModule],
  templateUrl: './clients-component.html',
  styleUrl: './clients-component.scss'
})
export class ClientsComponent {
  protected clients: ClientModel[] = []
  private readonly _clientService = inject(ClientService);
  private readonly _notificationService = inject(NotificationService);

  ngOnInit() : void{
    this.getClients();
  }

  private getClients() : void{
    this._clientService.getClients().subscribe({
      next: (data) => {
        this.clients = data;
      },
      error: (error) => {
        this._notificationService.error("Erro ao buscar clientes!");
      }
    });
  }

  onDeleteClient(client:ClientModel) : void{
    this._clientService.deleteClient(client.id).subscribe({
      next: (data) => {
        this.clients.splice(this.clients.indexOf(client),1);
        this._notificationService.success("Cliente deletado com sucesso!");
      },
      error: (error) => {
        this._notificationService.error("Erro ao deletar cliente!");
      }
    });
  }

}
