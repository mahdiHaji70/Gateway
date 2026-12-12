import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { TranslateService } from '@ngx-translate/core';
import { finalize } from 'rxjs';
import { showApiError } from '../../../../shared/services/api-error-handler.service';
import { StoreExitDocument } from '../../models/store-exit-document.model';
import { StoreExitDocumentService } from '../../services/store-exit-document.service';

@Component({
  selector: 'app-validate-store-exit-document',
  templateUrl: './validate-store-exit-document.component.html',
  styleUrl: './validate-store-exit-document.component.scss'
})
export class ValidateStoreExitDocumentComponent {
  document?: StoreExitDocument;
  isLoading = false;
  isSaving = false;
  readonly bulkCargoTypeId = '247ad1d0-085d-49a9-5455-08dee1c5f5d8';

  form = new FormGroup({
    packNb: new FormControl<number | null>(0, [Validators.required, Validators.min(0)]),
    weight: new FormControl<number | null>(null, [Validators.required, Validators.min(0.000001)])
  });

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private service: StoreExitDocumentService,
    private messageService: MessageService,
    private translate: TranslateService
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.router.navigate(['/operation/store-exit-document']);
      return;
    }

    this.isLoading = true;
    this.service.getById(id).pipe(finalize(() => this.isLoading = false)).subscribe({
      next: (response: any) => {
        this.document = response.data;
        if (this.isBulk) {
          this.form.controls.packNb.setValue(0);
        }
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  get isBulk(): boolean {
    return this.document?.cargoTypeId?.toLowerCase() === this.bulkCargoTypeId;
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (!this.document || this.document.stateCode !== 'Issued' || this.form.invalid || this.isSaving) return;

    const value = this.form.getRawValue();
    this.isSaving = true;
    this.service.validate(this.document.id, {
      packNb: this.isBulk ? 0 : value.packNb ?? 0,
      weight: value.weight ?? 0
    }).pipe(finalize(() => this.isSaving = false)).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: this.translate.instant('storeExitDocument.validatedSuccessfully')
        });
        this.router.navigate(['/operation/store-exit-document']);
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }
}
