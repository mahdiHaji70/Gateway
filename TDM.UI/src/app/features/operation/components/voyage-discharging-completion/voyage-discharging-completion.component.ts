import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { MessageService } from 'primeng/api';
import { finalize } from 'rxjs';
import { DropdownOption } from '../../../../shared/models/drop-down-option-model';
import { showApiError } from '../../../../shared/services/api-error-handler.service';
import { LocalStorageService } from '../../../../shared/services/local-storage.service';
import { VoyageCompletionService } from '../../services/voyage-completion.service';

@Component({
  selector: 'app-voyage-discharging-completion',
  templateUrl: './voyage-discharging-completion.component.html',
  styleUrl: './voyage-discharging-completion.component.scss'
})
export class VoyageDischargingCompletionComponent {
  voyages: DropdownOption[] = [];
  isLoadingVoyages = false;
  isSubmitting = false;

  form = new FormGroup({
    voyage: new FormControl<DropdownOption | null>(null, Validators.required)
  });

  constructor(
    private voyageCompletionService: VoyageCompletionService,
    private localStorageService: LocalStorageService,
    private messageService: MessageService,
    private translate: TranslateService) { }

  ngOnInit(): void {
    this.loadVoyages();
  }

  loadVoyages(search: string = ''): void {
    this.isLoadingVoyages = true;
    this.voyageCompletionService.getVoyageLookup(search).pipe(
      finalize(() => this.isLoadingVoyages = false)
    ).subscribe({
      next: (response: any) => {
        this.voyages = (response.data?.items ?? []).map((voyage: any) =>
          new DropdownOption(voyage.id, `${voyage.voyageNo} / ${voyage.noticeNo}`));
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  sendCompletion(): void {
    const voyageId = this.form.controls.voyage.value?.id;
    if (!voyageId || this.isSubmitting) return;

    const terminalCode = this.localStorageService.getItem('terminalCode');
    if (!terminalCode) {
      this.messageService.add({
        severity: 'error',
        summary: this.translate.instant('voyageCompletion.failed'),
        detail: this.translate.instant('voyageCompletion.terminalCodeUnavailable')
      });
      return;
    }

    this.isSubmitting = true;
    this.voyageCompletionService.sendDischargingCompletion(voyageId, terminalCode).pipe(
      finalize(() => this.isSubmitting = false)
    ).subscribe({
      next: (response: any) => {
        if (response?.data === true) {
          this.messageService.add({
            severity: 'success',
            summary: this.translate.instant('voyageCompletion.dischargingSucceeded')
          });
          return;
        }

        this.messageService.add({
          severity: 'error',
          summary: this.translate.instant('voyageCompletion.failed'),
          detail: response?.isSuccessful === false && response?.message
            ? response.message
            : this.translate.instant('voyageCompletion.dischargingReturnedFalse')
        });
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }
}
