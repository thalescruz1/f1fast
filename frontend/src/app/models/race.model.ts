export type RaceStatus =
  | 'Upcoming'
  | 'BettingOpen'
  | 'BettingClosed'
  | 'InProgress'
  | 'Finished'
  | 'Cancelled';

export interface RaceDriver {
  driverId: number;
  driverName: string;
  teamName: string;
  nationality: string;
  number: number;
  photoUrl?: string;
  odds: number;
  finishPosition?: number;
}

export interface Race {
  id: number;
  name: string;
  circuit: string;
  country: string;
  flagUrl?: string;
  raceDate: string;
  bettingDeadline: string;
  status: RaceStatus;
  season: number;
  round: number;
  drivers: RaceDriver[];
}
