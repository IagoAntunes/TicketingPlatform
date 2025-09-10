import { inject, Injectable } from '@angular/core';
import { MessageService } from 'primeng/api';

@Injectable({
    providedIn: 'root'
})
export class NotificationService {
    private readonly messageService = inject(MessageService);
    success(detail: string, summary: string = 'Sucesso'): void {
        this.messageService.add({ severity: 'success', summary, detail });
    }
    error(detail: string, summary: string = 'Erro'): void {
        this.messageService.add({ severity: 'error', summary, detail });
    }
    info(detail: string, summary: string = 'Info'): void {
        this.messageService.add({ severity: 'info', summary, detail });
    }
    warn(detail: string, summary: string = 'Atenção'): void {
        this.messageService.add({ severity: 'warn', summary, detail });
    }
}