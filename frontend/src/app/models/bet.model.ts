export type BetStatus = 'Pending' | 'Won' | 'Lost' | 'Cancelled' | 'Refunded';
export type BetType = 'RaceWinner' | 'PodiumFinish' | 'TopFive' | 'FastestLap' | 'PolePosition';

export interface Bet {
  id: number;
  raceId: number;
  raceName: string;
  driverId: number;
  driverName: string;
  type: BetType;
  amount: number;
  odds: number;
  potentialPayout: number;
  status: BetStatus;
  placedAt: string;
  settledAt?: string;
}

export interface PlaceBetRequest {
  raceId: number;
  driverId: number;
  type: BetType;
  amount: number;
}

export interface BetSummary {
  totalBets: number;
  wonBets: number;
  lostBets: number;
  pendingBets: number;
  totalWagered: number;
  totalWon: number;
  netProfit: number;
}
