import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { TranslateService } from '@ngx-translate/core';
import { finalize } from 'rxjs';
import { FormControl, FormGroup } from '@angular/forms';
import { DropdownOption } from '../../../../shared/models/drop-down-option-model';
import { showApiError } from '../../../../shared/services/api-error-handler.service';
import { BasicInformationService } from '../../../basic-information/services/basic-information.service';
import { StoreExitDocument } from '../../models/store-exit-document.model';
import { StoreExitDocumentService } from '../../services/store-exit-document.service';

@Component({
  selector: 'app-store-exit-document-list',
  templateUrl: './store-exit-document-list.component.html',
  styleUrl: './store-exit-document-list.component.scss'
})
export class StoreExitDocumentListComponent {
  documents: StoreExitDocument[] = [];
  totalRecords = 0;
  pageSize = 10;
  currentPage = 1;
  isLoading = false;
  showFilters = false;
  storeReceiptOptions: DropdownOption[] = [];
  stateOptions: DropdownOption[] = [];
  private hasLoaded = false;
  filtersForm = new FormGroup({
    search: new FormControl<string>(''),
    dateFrom: new FormControl<Date | null>(null),
    dateTo: new FormControl<Date | null>(null),
    storeReceipt: new FormControl<DropdownOption | null>(null),
    state: new FormControl<DropdownOption | null>(null)
  });

  constructor(
    private service: StoreExitDocumentService,
    private router: Router,
    private confirmationService: ConfirmationService,
    private messageService: MessageService,
    private translate: TranslateService,
    private basicInformationService: BasicInformationService
  ) { }

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(pageNumber = this.currentPage, pageSize = this.pageSize): void {
    this.currentPage = pageNumber;
    this.pageSize = pageSize;
    this.isLoading = true;
    this.hasLoaded = true;
    this.service.getPaged(pageNumber, pageSize, this.getFilters())
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: (response: any) => {
          this.documents = response.data?.items ?? [];
          this.totalRecords = response.data?.totalCount ?? 0;
        },
        error: (error: any) => showApiError(this.messageService, error)
      });
  }

  onPageChange(event: any): void {
    const pageNumber = Math.floor((event.first ?? 0) / event.rows) + 1;
    if (this.hasLoaded && pageNumber === this.currentPage && event.rows === this.pageSize) return;
    this.loadDocuments(pageNumber, event.rows);
  }

  toggleFilters(): void {
    this.showFilters = !this.showFilters;
    if (!this.showFilters) return;

    if (!this.storeReceiptOptions.length) this.loadStoreReceipts();
    if (!this.stateOptions.length) this.loadStates();
  }

  loadStoreReceipts(search = ''): void {
    this.service.getStoreReceipts(search).subscribe({
      next: (response: any) => {
        const items = response.data?.items ?? [];
        this.storeReceiptOptions = items.map((receipt: any) => {
          const reference = receipt.ipasDeclarationNo || receipt.voyageNoticeNo;
          const label = [receipt.ipasStoreReceiptNo, reference, receipt.consigneeName]
            .filter(Boolean)
            .join(' / ');
          return new DropdownOption(receipt.id, label || receipt.id);
        });
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  loadStates(search = ''): void {
    this.basicInformationService.getLookup('StoreExitDocumentStates', search).subscribe({
      next: (response: any) => {
        this.stateOptions = (response.data?.items ?? [])
          .map((state: any) => new DropdownOption(state.id, state.name));
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  applyFilters(): void {
    this.loadDocuments(1, this.pageSize);
  }

  clearFilters(): void {
    this.filtersForm.reset({
      search: '',
      dateFrom: null,
      dateTo: null,
      storeReceipt: null,
      state: null
    });
    this.loadDocuments(1, this.pageSize);
  }

  private getFilters() {
    const value = this.filtersForm.getRawValue();
    return {
      search: value.search || undefined,
      dateFrom: value.dateFrom,
      dateTo: value.dateTo,
      storeReceiptId: value.storeReceipt?.id,
      stateId: value.state?.id
    };
  }

  onAdd(): void {
    this.router.navigate(['/operation/store-exit-document/new']);
  }

  onValidate(document: StoreExitDocument): void {
    this.router.navigate(['/operation/store-exit-document/validate', document.id]);
  }

  canCancel(document: StoreExitDocument): boolean {
    return document.stateCode !== 'Cancelled' && !document.ipasDeliveryId;
  }

  canSendToIpas(document: StoreExitDocument): boolean {
    return document.stateCode === 'Validated' && !document.ipasDeliveryId;
  }

  cancel(document: StoreExitDocument): void {
    this.confirmationService.confirm({
      message: this.translate.instant('storeExitDocument.cancelConfirm'),
      header: this.translate.instant('storeExitDocument.cancelTitle'),
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      acceptLabel: this.translate.instant('common.yes'),
      rejectLabel: this.translate.instant('common.no'),
      accept: () => this.service.cancel(document.id).subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: this.translate.instant('storeExitDocument.cancelledSuccessfully')
          });
          this.loadDocuments();
        },
        error: (error: any) => showApiError(this.messageService, error)
      })
    });
  }

  sendToIpas(document: StoreExitDocument): void {
    this.confirmationService.confirm({
      message: this.translate.instant('storeExitDocument.sendConfirm'),
      header: this.translate.instant('storeExitDocument.sendTitle'),
      icon: 'pi pi-send',
      acceptLabel: this.translate.instant('common.yes'),
      rejectLabel: this.translate.instant('common.no'),
      accept: () => this.service.sendToIpas(document.id).subscribe({
        next: (response: any) => {
          if (response.data?.isSent) {
            this.messageService.add({
              severity: 'success',
              summary: this.translate.instant('storeExitDocument.sentSuccessfully')
            });
            this.loadDocuments();
          } else {
            this.messageService.add({
              severity: 'error',
              summary: this.translate.instant('storeExitDocument.sendFailed'),
              detail: response.data?.errorMessage || this.translate.instant('storeExitDocument.sendFailed')
            });
          }
        },
        error: (error: any) => showApiError(this.messageService, error)
      })
    });
  }
}
