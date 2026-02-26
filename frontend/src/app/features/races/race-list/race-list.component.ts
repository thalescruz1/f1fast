import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { RaceService } from '../../../core/services/race.service';
import { Race, RaceStatus } from '../../../models/race.model';

@Component({
  selector: 'app-race-list',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './race-list.component.html',
  styleUrl: './race-list.component.scss'
})
export class RaceListComponent implements OnInit {
  races = signal<Race[]>([]);
  loading = signal(true);
  selectedStatus = signal<RaceStatus | undefined>(undefined);

  readonly statusOptions: { label: string; value: RaceStatus | undefined }[] = [
    { label: 'Todas', value: undefined },
    { label: 'Apostas Abertas', value: 'BettingOpen' },
    { label: 'Próximas', value: 'Upcoming' },
    { label: 'Encerradas', value: 'Finished' }
  ];

  constructor(private raceService: RaceService) {}

  ngOnInit(): void {
    this.loadRaces();
  }

  loadRaces(): void {
    this.loading.set(true);
    this.raceService.getAll(undefined, this.selectedStatus()).subscribe({
      next: races => {
        this.races.set(races);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  setStatus(status: RaceStatus | undefined): void {
    this.selectedStatus.set(status);
    this.loadRaces();
  }

  getStatusLabel(status: RaceStatus): string {
    const labels: Record<RaceStatus, string> = {
      Upcoming: 'Em Breve',
      BettingOpen: 'Apostas Abertas',
      BettingClosed: 'Apostas Encerradas',
      InProgress: 'Em Andamento',
      Finished: 'Finalizada',
      Cancelled: 'Cancelada'
    };
    return labels[status];
  }

  getStatusClass(status: RaceStatus): string {
    const classes: Record<RaceStatus, string> = {
      Upcoming: 'badge-info',
      BettingOpen: 'badge-success',
      BettingClosed: 'badge-warning',
      InProgress: 'badge-warning',
      Finished: 'badge-secondary',
      Cancelled: 'badge-danger'
    };
    return classes[status];
  }
}
