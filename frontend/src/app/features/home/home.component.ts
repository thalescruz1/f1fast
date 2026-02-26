import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RaceService } from '../../core/services/race.service';
import { Race } from '../../models/race.model';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit {
  upcomingRaces = signal<Race[]>([]);
  loading = signal(true);

  constructor(private raceService: RaceService) {}

  ngOnInit(): void {
    this.raceService.getAll(undefined, 'BettingOpen').subscribe({
      next: races => {
        this.upcomingRaces.set(races.slice(0, 3));
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
