import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { finalize } from 'rxjs';
import { DropdownOption } from '../../../../shared/models/drop-down-option-model';
import { showApiError } from '../../../../shared/services/api-error-handler.service';
import {
  ApprovedLoadingPermitOption,
  CreateStoreExitDocumentRequest,
  StoreExitReceiptOption
} from '../../models/store-exit-document.model';
import { StoreExitDocumentService } from '../../services/store-exit-document.service';

@Component({
  selector: 'app-store-exit-document',
  templateUrl: './store-exit-document.component.html',
  styleUrl: './store-exit-document.component.scss'
})
export class StoreExitDocumentComponent {
  storeReceiptOptions: DropdownOption[] = [];
  permitOptions: DropdownOption[] = [];
  private storeReceiptsById = new Map<string, StoreExitReceiptOption>();
  private permitsById = new Map<string, ApprovedLoadingPermitOption>();
  selectedStoreReceipt?: StoreExitReceiptOption;
  selectedPermit?: ApprovedLoadingPermitOption;
  isLoadingPermits = false;
  isSaving = false;

  form = new FormGroup({
    storeReceipt: new FormControl<DropdownOption | null>(null, Validators.required),
    loadingPermit: new FormControl<DropdownOption | null>(null, Validators.required),
    vehicleNumber: new FormControl<string>('', [Validators.required, Validators.maxLength(100)]),
    date: new FormControl<Date | null>(new Date(), Validators.required)
  });

  constructor(
    private storeExitDocumentService: StoreExitDocumentService,
    private messageService: MessageService,
    private translate: TranslateService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadStoreReceipts();
  }

  loadStoreReceipts(search = ''): void {
    this.storeExitDocumentService.getStoreReceipts(search).subscribe({
      next: (response: any) => {
        const items: StoreExitReceiptOption[] = response.data?.items ?? [];
        this.storeReceiptsById = new Map<string, StoreExitReceiptOption>(
          items.map(item => [item.id, item] as const));
        this.storeReceiptOptions = items.map(item => {
          const reference = item.ipasDeclarationNo || item.voyageNoticeNo;
          const label = [item.ipasStoreReceiptNo, reference, item.consigneeName]
            .filter(Boolean)
            .join(' / ');
          return new DropdownOption(item.id, label || item.id);
        });
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  onStoreReceiptSelected(option: DropdownOption | null): void {
    this.selectedStoreReceipt = option ? this.storeReceiptsById.get(option.id) : undefined;
    this.selectedPermit = undefined;
    this.permitOptions = [];
    this.permitsById.clear();
    this.form.patchValue({ loadingPermit: null });

    if (!this.selectedStoreReceipt) return;

    const receipt = this.selectedStoreReceipt;
    const arrivalTypeCode = String(receipt.arrivalTypeCode);
    if (arrivalTypeCode !== '0' && arrivalTypeCode !== '1') {
      this.messageService.add({
        severity: 'error',
        summary: this.translate.instant('storeExitDocument.unsupportedArrivalType')
      });
      return;
    }

    if (!receipt.ipasStoreReceiptId) {
      this.messageService.add({
        severity: 'error',
        summary: this.translate.instant('storeExitDocument.missingIpasReceiptId')
      });
      return;
    }

    this.isLoadingPermits = true;
    const permitsRequest = arrivalTypeCode === '0'
      ? this.storeExitDocumentService.getApprovedVesselLoadingPermits(receipt.ipasStoreReceiptId)
      : this.storeExitDocumentService.getApprovedLoadingPermits(receipt.ipasStoreReceiptId);

    permitsRequest.pipe(finalize(() => this.isLoadingPermits = false)).subscribe({
      next: (response: any) => {
        const permits: ApprovedLoadingPermitOption[] = response.data ?? [];
        this.permitsById = new Map<string, ApprovedLoadingPermitOption>(
          permits.map(permit => [permit.id, permit] as const));
        this.permitOptions = permits.map(permit => {
          const expiration = permit.expirationDate
            ? new Date(permit.expirationDate).toLocaleDateString()
            : '';
          const label = [permit.serialNo, permit.ownerName, expiration]
            .filter(value => value !== null && value !== undefined && value !== '')
            .join(' / ');
          return new DropdownOption(permit.id, label || permit.id);
        });
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  onPermitSelected(option: DropdownOption | null): void {
    this.selectedPermit = option ? this.permitsById.get(option.id) : undefined;
  }

  get exitDirectionKey(): string | undefined {
    const arrivalTypeCode = String(this.selectedStoreReceipt?.arrivalTypeCode);
    if (arrivalTypeCode === '0') return 'storeExitDocument.vesselExit';
    if (arrivalTypeCode === '1') return 'storeExitDocument.landExit';
    return undefined;
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || !this.selectedStoreReceipt || !this.selectedPermit || this.isSaving) return;

    const value = this.form.getRawValue();
    const request: CreateStoreExitDocumentRequest = {
      storeReceiptId: this.selectedStoreReceipt.id,
      vehicleNumber: value.vehicleNumber?.trim() ?? '',
      loadingPermitId: this.selectedPermit.id,
      date: value.date!
    };

    this.isSaving = true;
    this.storeExitDocumentService.create(request)
      .pipe(finalize(() => this.isSaving = false))
      .subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: this.translate.instant('storeExitDocument.createdSuccessfully')
          });
          this.router.navigate(['/operation/store-exit-document']);
        },
        error: (error: any) => showApiError(this.messageService, error)
      });
  }
}
