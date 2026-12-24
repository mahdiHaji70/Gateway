export class VesselDischargeFull {
  id?: string;
  manifestItemNo!: string;
  manifestNo!: string;
  containerNo?: string;
  storeName!: string;
  transportTypeName?: string;
  dischargeDate!: Date;
  packNB!: number;
  weight!: number;
  isDangerous!: boolean;
  isSend!: boolean;
}
