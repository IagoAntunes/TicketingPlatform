import { ServiceModel } from '../../models/service.model';
import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { SelectModule } from 'primeng/select';
import { ServicesService } from '../../services/services-service';
import { TicketService } from '../../services/ticket-service';
import { NotificationService } from '../../../../../core/services/notificationService';
import { Router } from '@angular/router';
import { CreateServiceRequest } from '../../models/createService.request';
import { CreateTicketRequest } from '../../models/createTicket.request';
@Component({
  selector: 'app-create-ticket-component',
  imports: [
    CommonModule,
    FormsModule,
    InputTextModule,
    ButtonModule,
    SelectModule
  ],
  standalone: true,
  templateUrl: './create-ticket-component.html',
  styleUrl: './create-ticket-component.scss'
})
export class CreateTicketComponent {
  private readonly _service = inject(ServicesService);
  private readonly _ticketService = inject(TicketService);
  private readonly _notificationService = inject(NotificationService);
  private readonly _router = inject(Router);

  protected title:string | undefined;
  protected description:string | undefined
  
  protected services: ServiceModel[] = [];

  protected selectedService: ServiceModel | undefined;

  ngOnInit(){
    this._getServices();
  }

  private _getServices(){
    this._service.getServices().subscribe({
      next: (data) => {
        this.services = data;
      },
      error: (error) => {
        this._notificationService.error("Falha ao consultar serviços");
      }

    });
  }
  private clear(){
    this.title = undefined;
    this.description = undefined;
    this.selectedService = undefined;
  }

  protected createTicket(){
    var request: CreateTicketRequest = {
      title: this.title!,
      description: this.description!,
      serviceCategoryId: this.selectedService?.id!,
    }
    this._ticketService.createTicket(request).subscribe({
      next:(data) => {
          this._notificationService.success("Ticket criado com sucesso");
          this.clear();
      },
      error: (error) => {
        this._notificationService.error("Falha ao criar ticket");
      }
    });
  }

}
