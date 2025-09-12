import { Component, inject } from '@angular/core';
import { ServiceModel } from '../../models/service.model';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ServicesService } from '../../services/services-service';
import { NotificationService } from '../../../../../core/services/notificationService';
import { DialogModule } from 'primeng/dialog';
import { CreateServiceRequest } from '../../models/createService.request';

@Component({
  selector: 'app-services-component',
  imports: [TableModule, ButtonModule,FormsModule, InputTextModule,CommonModule,DialogModule,InputTextModule],
  templateUrl: './services-component.html',
  styleUrl: './services-component.scss'
})
export class ServicesComponent {
  protected services: ServiceModel[] = [];
  private _service: ServicesService = inject(ServicesService);
  private _notificationService: NotificationService = inject(NotificationService);

  protected title: string | undefined;
  protected price: number | undefined;


  protected displayDialog: boolean = false;


  ngOnInit(){
    this.getServices();
  }

  protected showDialog(){
    this.displayDialog = true;
  }

  protected saveService() : void{
    var request:CreateServiceRequest = {
      name: this.title!,
      price: this.price!
    }
    this._service.createService(request).subscribe({
      next: (data) => {
        this._notificationService.success('Serviço criado com sucesso');
        this.displayDialog = false;
        this.title = undefined;
        this.price = undefined;
        this.getServices();
      },
      error: (error) => {
        this._notificationService.error('Erro ao criar serviço');
      }
    });
  }


  private getServices(){
    this._service.getServices().subscribe(
      {
        next: (services) => {
          this.services = services;
        },
        error: (error) => {
          this._notificationService.error('Erro ao carregar os serviços');
        }
      }

    );
  }

  protected onChangeStatusService(service:ServiceModel){
    this._service.changeStatus(service.id).subscribe({
      next: (data) => {
        this._notificationService.success('Status do serviço alterado com sucesso');
        this.getServices();
      },
      error: (error) => {
        this._notificationService.error('Erro ao alterar status do serviço');
      }
    });
  }

}
