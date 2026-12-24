import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { GateInListComponent } from './components/gate-in/gate-in-list/gate-in-list.component';
import { GateInComponent } from './components/gate-in/gate-in.component';
import { GateOutListComponent } from './components/gate-out/gate-out-list/gate-out-list.component';
import { GateOutComponent } from './components/gate-out/gate-out.component';
import { WeighBridgeListComponent } from './components/weigh-bridge/weigh-bridge-list/weigh-bridge-list.component';
import { WeighBridgeComponent } from './components/weigh-bridge/weigh-bridge.component';
import { DischargeListComponent } from './components/discharge/discharge-list/discharge-list.component';
import { DischargeComponent } from './components/discharge/discharge.component';
import { OperationPlanningListComponent } from './components/operation-planning/operation-planning-list/operation-planning-list.component';
import { OperationPlanningComponent } from './components/operation-planning/operation-planning.component';
import { CargoArrivalListComponent } from './components/cargo-arrival/cargo-arrival-list/cargo-arrival-list.component';
import { CargoArrivalComponent } from './components/cargo-arrival/cargo-arrival.component';
import { OperationAggregationComponent } from './components/operation-aggregation/operation-aggregation.component';
import { ChangePackageComponent } from './components/change-package/change-package.component';
import { StoreReceiptRequestComponent } from './components/store-receipt-request/store-receipt-request.component';
import { StuffComponent } from './components/stuff/stuff.component';
import { ExitFromStoreListComponent } from './components/exit-from-store-list/exit-from-store-list.component';
import { ExitFromStoreComponent } from './components/exit-from-store-list/exit-from-store/exit-from-store.component';
import { SendDischargeComponent } from './components/discharge/send-discharge/send-discharge.component';
import { VesselDischargeComponent } from './components/vessel-discharge/vessel-discharge.component';
import { VesselDischargeListComponent } from './components/vessel-discharge/vessel-discharge-list/vessel-discharge-list.component';
import { SendVesselDischargeComponent } from './components/vessel-discharge/send-vessel-discharge/send-vessel-discharge.component';
import { LoadingPermitComponent } from './components/loading-permit/loading-permit.component';
import { VesselLoadingPermitComponent } from './components/vessel-loading-permit/vessel-loading-permit.component';
import { StoreExitDocumentComponent } from './components/store-exit-document/store-exit-document.component';
import { StoreExitDocumentListComponent } from './components/store-exit-document/store-exit-document-list.component';
import { ValidateStoreExitDocumentComponent } from './components/store-exit-document/validate-store-exit-document.component';
import { VoyageLoadingCompletionComponent } from './components/voyage-loading-completion/voyage-loading-completion.component';
import { VoyageDischargingCompletionComponent } from './components/voyage-discharging-completion/voyage-discharging-completion.component';

const routes: Routes = [  
  { path: 'gate-in-list', component: GateInListComponent},
  { path: 'gate-in', component: GateInComponent},
  { path: 'gate-in/:id', component: GateInComponent},  

  { path: 'gate-out-list', component: GateOutListComponent},
  { path: 'gate-out', component: GateOutComponent},
  { path: 'gate-out/:id', component: GateOutComponent},  

  { path: 'weigh-bridge-list', component: WeighBridgeListComponent},
  { path: 'weigh-bridge', component: WeighBridgeComponent},
  { path: 'weigh-bridge/:id', component: WeighBridgeComponent},  

  { path: 'discharge-list', component: DischargeListComponent},
  { path: 'discharge', component: DischargeComponent},
  { path: 'discharge/:id', component: DischargeComponent},

  { path: 'vessel-discharge-list', component: VesselDischargeListComponent},
  { path: 'vessel-discharge', component: VesselDischargeComponent},
  { path: 'vessel-discharge/:id', component: VesselDischargeComponent},
  { path: 'send-vessel-discharge', component: SendVesselDischargeComponent},

  { path: 'operation-planning-list', component: OperationPlanningListComponent},
  { path: 'operation-planning', component: OperationPlanningComponent},
  { path: 'operation-planning/:id', component: OperationPlanningComponent},
  
  { path: 'cargo-arrival-list', component: CargoArrivalListComponent},
  { path: 'cargo-arrival', component: CargoArrivalComponent},
  { path: 'cargo-arrival/:id', component: CargoArrivalComponent},

  { path: 'operation-aggregation-list', component: OperationAggregationComponent},
  { path: 'change-package', component: ChangePackageComponent},
  { path: 'stuff', component: StuffComponent},
  { path: 'store-request', component: StoreReceiptRequestComponent},
    
  { path: 'exit-from-store-list', component: ExitFromStoreListComponent},
  { path: 'exit-from-store', component: ExitFromStoreComponent},
  { path: 'exit-from-store/:id', component: ExitFromStoreComponent},
  
  { path: 'send-discharge', component: SendDischargeComponent},
  { path: 'store-exit-document/new', component: StoreExitDocumentComponent},
  { path: 'store-exit-document/validate/:id', component: ValidateStoreExitDocumentComponent},
  { path: 'store-exit-document', component: StoreExitDocumentListComponent},
  { path: 'voyage-loading-completion', component: VoyageLoadingCompletionComponent},
  { path: 'voyage-discharging-completion', component: VoyageDischargingCompletionComponent},
  { path: 'loading-permit/:id/:srNo', component: LoadingPermitComponent},
  { path: 'vessel-loading-permit/:id/:srNo', component: VesselLoadingPermitComponent},
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class OperationRoutingModule { }
