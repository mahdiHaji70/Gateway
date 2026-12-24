import { Component } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { MessageService } from 'primeng/api';
import { finalize } from 'rxjs';
import { DropdownOption } from '../../../../shared/models/drop-down-option-model';
import { showApiError } from '../../../../shared/services/api-error-handler.service';
import { LocalStorageService } from '../../../../shared/services/local-storage.service';
import { TallyQuantityVariance } from '../../models/tally-quantity-variance.model';
import { TallyQuantityVarianceService } from '../../services/tally-quantity-variance.service';

@Component({
  selector: 'app-tally-quantity-variances',
  templateUrl: './tally-quantity-variances.component.html',
  styleUrl: './tally-quantity-variances.component.scss'
})
export class TallyQuantityVariancesComponent {
  voyages: DropdownOption[] = [];
  variances: TallyQuantityVariance[] = [];
  selectedVoyage?: DropdownOption;
  isLoading = false;
  confirmingIds = new Set<string>();

  form = new FormGroup({
    voyage: new FormControl<DropdownOption | null>(null)
  });

  constructor(
    private tallyQuantityVarianceService: TallyQuantityVarianceService,
    private localStorageService: LocalStorageService,
    private messageService: MessageService,
    private translate: TranslateService) { }

  ngOnInit() {
    this.loadVoyages();
  }

  loadVoyages(search: string = '') {
    this.tallyQuantityVarianceService.getVoyageLookup(search).subscribe({
      next: (res: any) => {
        this.voyages = (res.data?.items || []).map((voyage: any) =>
          new DropdownOption(voyage.id, `${voyage.voyageNo} / ${voyage.noticeNo}`));
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  onVoyageSelected(voyage?: DropdownOption) {
    this.selectedVoyage = voyage;
    this.variances = [];
    if (!voyage?.id) return;

    this.isLoading = true;
    this.tallyQuantityVarianceService.getByVoyageId(voyage.id).pipe(
      finalize(() => this.isLoading = false)
    ).subscribe({
      next: (res: any) => this.variances = res.data || [],
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  onVoyageCleared() {
    this.selectedVoyage = undefined;
    this.variances = [];
  }

  confirm(variance: TallyQuantityVariance) {
    const terminalCode = this.localStorageService.getItem('terminalCode');
    if (!terminalCode) {
      this.messageService.add({
        severity: 'error',
        summary: this.translate.instant('tallyQuantityVariance.confirmationFailed'),
        detail: this.translate.instant('tallyQuantityVariance.terminalUnavailable')
      });
      return;
    }

    this.confirmingIds.add(variance.id);
    this.tallyQuantityVarianceService.confirm(variance.id, terminalCode).pipe(
      finalize(() => this.confirmingIds.delete(variance.id))
    ).subscribe({
      next: (res: any) => {
        if (res?.data === true) {
          variance.isApproved = true;
          variance.approvedAt = new Date().toISOString();
          variance.isApprovedByOperator = true;
          this.messageService.add({
            severity: 'success',
            summary: this.translate.instant('tallyQuantityVariance.confirmationSucceeded')
          });
        } else {
          this.messageService.add({
            severity: 'error',
            summary: this.translate.instant('tallyQuantityVariance.confirmationFailed'),
            detail: res?.isSuccessful === false && res?.message
              ? res.message
              : this.translate.instant('tallyQuantityVariance.confirmationReturnedFalse')
          });
        }
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }
}
