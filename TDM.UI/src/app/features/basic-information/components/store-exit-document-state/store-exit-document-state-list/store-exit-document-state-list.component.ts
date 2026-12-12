import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { TranslateService } from '@ngx-translate/core';
import { showApiError } from '../../../../../shared/services/api-error-handler.service';
import { StoreExitDocumentState } from '../../../models/store-exit-document-state.model';
import { BasicInformationService } from '../../../services/basic-information.service';

@Component({
  selector: 'app-store-exit-document-state-list',
  templateUrl: './store-exit-document-state-list.component.html',
  styleUrl: './store-exit-document-state-list.component.scss'
})
export class StoreExitDocumentStateListComponent {
  private readonly translate = inject(TranslateService);
  private readonly systemStateCodes = ['Issued', 'Validated', 'Cancelled'];

  totalRecords = 0;
  pageSize = 10;
  currentPage = 1;
  search = '';
  storeExitDocumentStates: StoreExitDocumentState[] = [];

  constructor(
    private basicInformationService: BasicInformationService,
    private router: Router,
    private messageService: MessageService,
    private confirmationService: ConfirmationService
  ) {}

  loadStoreExitDocumentStates(
    pageNumber: number = this.currentPage,
    pageSize: number = this.pageSize
  ): void {
    this.currentPage = pageNumber;
    this.pageSize = pageSize;
    this.basicInformationService
      .getAll('StoreExitDocumentStates', pageNumber, pageSize, this.search)
      .subscribe({
        next: (response: any) => {
          this.totalRecords = response.data.totalCount;
          this.storeExitDocumentStates = response.data.items.map(
            (item: any) => new StoreExitDocumentState(item.code, item.name, item.id)
          );
        },
        error: (error: any) => showApiError(this.messageService, error)
      });
  }

  onPageChange(event: any): void {
    const pageNumber = Math.floor(event.first / event.rows) + 1;
    this.loadStoreExitDocumentStates(pageNumber, event.rows);
  }

  onSearch(): void {
    this.loadStoreExitDocumentStates(1, this.pageSize);
  }

  onAdd(): void {
    this.router.navigate(['/store-exit-document-state']);
  }

  onEdit(id: string): void {
    this.router.navigate(['/store-exit-document-state', id]);
  }

  canDelete(state: StoreExitDocumentState): boolean {
    return !this.systemStateCodes.some(code => code.toLowerCase() === state.code?.toLowerCase());
  }

  onDelete(event: Event, id: string): void {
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
        this.basicInformationService.removeBasicInformation('StoreExitDocumentStates', id).subscribe({
          next: () => {
            this.messageService.add({
              severity: 'info',
              summary: this.translate.instant('common.confirmed') as string,
              detail: this.translate.instant('common.recordDeleted') as string
            });
            this.loadStoreExitDocumentStates();
          },
          error: (error: any) => showApiError(this.messageService, error)
        });
      }
    });
  }
}
