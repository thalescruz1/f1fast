import { Component, OnInit, signal } from '@angular/core';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { BetService } from '../../../core/services/bet.service';
import { Bet, BetStatus, BetSummary } from '../../../models/bet.model';

@Component({
  selector: 'app-bet-list',
  standalone: true,
  imports: [DatePipe, CurrencyPipe],
  templateUrl: './bet-list.component.html',
  styleUrl: './bet-list.component.scss'
})
export class BetListComponent implements OnInit {
  bets = signal<Bet[]>([]);
  summary = signal<BetSummary | null>(null);
  loading = signal(true);

  constructor(private betService: BetService) {}

  ngOnInit(): void {
    this.betService.getMyBets().subscribe({
      next: bets => {
        this.bets.set(bets);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });

    this.betService.getSummary().subscribe({
      next: summary => this.summary.set(summary)
    });
  }

  getStatusClass(status: BetStatus): string {
    const classes: Record<BetStatus, string> = {
      Pending: 'badge-info',
      Won: 'badge-success',
      Lost: 'badge-danger',
      Cancelled: 'badge-secondary',
      Refunded: 'badge-warning'
    };
    return classes[status];
  }

  getStatusLabel(status: BetStatus): string {
    const labels: Record<BetStatus, string> = {
      Pending: 'Pendente',
      Won: 'Ganha',
      Lost: 'Perdida',
      Cancelled: 'Cancelada',
      Refunded: 'Reembolsada'
    };
    return labels[status];
  }

  getBetTypeLabel(type: string): string {
    const labels: Record<string, string> = {
      RaceWinner: 'Vencedor',
      PodiumFinish: 'Pódio',
      TopFive: 'Top 5',
      FastestLap: 'Volta Rápida',
      PolePosition: 'Pole Position'
    };
    return labels[type] ?? type;
  }
}
