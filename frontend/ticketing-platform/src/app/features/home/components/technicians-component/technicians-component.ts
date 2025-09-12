import { Component, inject } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { TechnicalModel } from '../../models/technical.model';
import { TechnicalService } from '../../services/technical-service';
import { CommonModule, SlicePipe } from '@angular/common';
import { NotificationService } from '../../../../../core/services/notificationService';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
@Component({
  selector: 'app-technicians-component',
  imports: [TableModule, ButtonModule, SlicePipe, FormsModule,FormsModule, InputTextModule,CommonModule],
  templateUrl: './technicians-component.html',
  styleUrl: './technicians-component.scss'
})
export class TechniciansComponent {
  private readonly _technicalService = inject(TechnicalService);
  private readonly _notificationService = inject(NotificationService);

  protected morningSchedules: string[] = ['08:00','09:00','10:00','11:00'];
  protected afternoonSchedules: string[] = ['12:00','13:00','14:00','15:00','16:00','17:00','18:00'];
  protected nightSchedules: string[] = ['19:00','20:00','21:00','22:00','23:00'];


  protected selectedSchedules:string[] = [];

  protected name:string | undefined;
  protected email:string | undefined;
  protected password:string | undefined;
  
  protected technicals: TechnicalModel[] = [];
  protected isAdding: boolean = false;



  ngOnInit() : void{
    this.getTechnicians();
  }

  getTechnicians(): void{
    this._technicalService.getTechnicians().subscribe({
      next: (data) => {
        this.technicals = data;
      },
      error: (error) => {
        console.error('Error fetching technicians:', error);
      }
    });
  }

  onCreateTechnical(): void{
    this.isAdding = true;
  }

  onDeleteTechnical(technical:TechnicalModel) : void{
    this._technicalService.deleteTechnical(technical.id).subscribe({
      next: (data) => {
        this.technicals.splice(this.technicals.indexOf(technical),1);
        this._notificationService.success("Técnico deletado com sucesso!");
      },
      error: (error) => {
        console.error('teste',error);
      }
    });
  }

  onBackToList() : void{
    this.isAdding = false;
  }


  selectSchedule(schedule:string) : void{
    console.log(this.name);
    console.log(this.email);
    console.log(this.password);
    const index = this.selectedSchedules.indexOf(schedule);
    if(index === -1){
      this.selectedSchedules.push(schedule);
    }
    else{
      this.selectedSchedules.splice(index,1);
    }
  }

  onSaveTechnical() : void{
    var request = {
      name: this.name!,
      email: this.email!,
      password: this.password!,
      schedules: this.selectedSchedules,
      role: 'TECHNICAL'
    }
    this._technicalService.createTechnical(request).subscribe(
      {
        next: (data) => {
          this._notificationService.success("Técnico criado com sucesso!");
          this.isAdding = false;
          this.getTechnicians();
        },
        error: (error) => {
          //
        }
      }
    );
  }

}
