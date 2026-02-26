import { Component, OnInit, signal, Input } from '@angular/core';
import { Router } from '@angular/router';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RaceService } from '../../../core/services/race.service';
import { BetService } from '../../../core/services/bet.service';
import { AuthService } from '../../../core/services/auth.service';
import { Race, RaceDriver } from '../../../models/race.model';
import { BetType } from '../../../models/bet.model';

@Component({
  selector: 'app-race-detail',
  standalone: true,
  imports: [DatePipe, CurrencyPipe, FormsModule],
  templateUrl: './race-detail.component.html',
  styleUrl: './race-detail.component.scss'
})
export class RaceDetailComponent implements OnInit {
  @Input() id!: string;

  race = signal<Race | null>(null);
  loading = signal(true);
  betError = signal('');
  betSuccess = signal('');
  placingBet = signal(false);

  selectedDriver = signal<RaceDriver | null>(null);
  betAmount = 10;
  betType: BetType = 'RaceWinner';

  isLoggedIn = this.authService.isLoggedIn;

  readonly betTypes: { value: BetType; label: string }[] = [
    { value: 'RaceWinner', label: 'Vencedor da Corrida' },
    { value: 'PodiumFinish', label: 'Pódio (Top 3)' },
    { value: 'TopFive', label: 'Top 5' },
    { value: 'FastestLap', label: 'Volta Mais Rápida' },
    { value: 'PolePosition', label: 'Pole Position' }
  ];

  constructor(
    private raceService: RaceService,
    private betService: BetService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.raceService.getById(+this.id).subscribe({
      next: race => {
        this.race.set(race);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.router.navigate(['/races']);
      }
    });
  }

  selectDriver(driver: RaceDriver): void {
    this.selectedDriver.set(driver);
    this.betError.set('');
    this.betSuccess.set('');
  }

  get potentialPayout(): number {
    const driver = this.selectedDriver();
    if (!driver || !this.betAmount) return 0;
    return this.betAmount * driver.odds;
  }

  placeBet(): void {
    const driver = this.selectedDriver();
    const race = this.race();
    if (!driver || !race || this.placingBet()) return;

    if (!this.isLoggedIn()) {
      this.router.navigate(['/auth/login']);
      return;
    }

    this.betError.set('');
    this.betSuccess.set('');
    this.placingBet.set(true);

    this.betService.placeBet({
      raceId: race.id,
      driverId: driver.driverId,
      type: this.betType,
      amount: this.betAmount
    }).subscribe({
      next: () => {
        this.betSuccess.set(`Aposta de R$ ${this.betAmount.toFixed(2)} realizada com sucesso!`);
        this.selectedDriver.set(null);
        this.placingBet.set(false);
        this.authService.updateBalance(
          (this.authService.currentUser()?.balance ?? 0) - this.betAmount
        );
      },
      error: (err) => {
        this.betError.set(err.error?.error ?? 'Erro ao realizar aposta.');
        this.placingBet.set(false);
      }
    });
  }

  getStatusLabel(status: string): string {
    const labels: Record<string, string> = {
      Upcoming: 'Em Breve',
      BettingOpen: 'Apostas Abertas',
      BettingClosed: 'Apostas Encerradas',
      InProgress: 'Em Andamento',
      Finished: 'Finalizada',
      Cancelled: 'Cancelada'
    };
    return labels[status] ?? status;
  }
}
