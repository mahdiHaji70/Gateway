import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Router } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { showApiError } from '../../../../../shared/services/api-error-handler.service';
import { TransportType } from '../../../models/transport-type.model';
import { BasicInformationService } from '../../../services/basic-information.service';

@Component({
  selector: 'app-transport-type-list',
  templateUrl: './transport-type-list.component.html',
  styleUrl: './transport-type-list.component.scss'
})
export class TransportTypeListComponent {
  private readonly translate = inject(TranslateService);
  totalRecords = 0;
  pageSize = 10;
  currentPage = 1;
  search = '';
  transportTypes: TransportType[] = [];

  constructor(
    private basicInformationService: BasicInformationService,
    private router: Router,
    private messageService: MessageService,
    private confirmationService: ConfirmationService) { }

  loadTransportTypes(pageNumber: number = this.currentPage, pageSize: number = this.pageSize) {
    this.currentPage = pageNumber;
    this.pageSize = pageSize;
    this.basicInformationService.getAll('TransportTypes', pageNumber, pageSize, this.search).subscribe({
      next: (res: any) => {
        this.totalRecords = res.data.totalCount;
        this.transportTypes = (res.data.items || []).map((item: any) => new TransportType(item.name, item.id));
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  onPageChange(event: any) {
    const pageNumber = Math.floor(event.first / event.rows) + 1;
    this.loadTransportTypes(pageNumber, event.rows);
  }

  onSearch() {
    this.loadTransportTypes(1, this.pageSize);
  }

  onAdd() { this.router.navigate(['/transport-type']); }

  onEdit(id: string) { this.router.navigate(['/transport-type', id]); }

  onDelete(event: any, id: string) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: this.translate.instant('common.deleteConfirm') as string,
      header: this.translate.instant('common.deleteConfirmation') as string,
      icon: 'pi pi-info-circle',
      acceptButtonStyleClass: 'p-button-danger p-button-text',
      rejectButtonStyleClass: 'p-button-text p-button-text',
      acceptLabel: this.translate.instant('common.yes') as string,
      rejectLabel: this.translate.instant('common.no') as string,
      acceptIcon: 'none',
      rejectIcon: 'none',
      accept: () => {
        this.basicInformationService.removeBasicInformation('TransportTypes', id).subscribe({
          next: () => {
            this.messageService.add({
              severity: 'info',
              summary: this.translate.instant('common.confirmed') as string,
              detail: this.translate.instant('common.recordDeleted') as string
            });
            this.loadTransportTypes();
          },
          error: (error: any) => showApiError(this.messageService, error)
        });
      }
    });
  }
}
