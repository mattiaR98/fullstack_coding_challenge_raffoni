import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SpeedService } from './speed.service';
import { DriverService, Driver } from './driver.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule], 
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  carA: { speed: number; driver: Driver | null } = { speed: 0, driver: null };
  carB: { speed: number; driver: Driver | null } = { speed: 0, driver: null };

  constructor(
    private speedService: SpeedService,
    private driverService: DriverService
  ) {}

  ngOnInit() {
    //  Carica driver random all'avvio
    this.driverService.getRandomDriver().subscribe(driver => this.carA.driver = driver);
    this.driverService.getRandomDriver().subscribe(driver => this.carB.driver = driver);

    //  Sottoscrizione WebSocket velocità
    this.speedService.speeds$.subscribe(speeds => {
      this.carA.speed = speeds.CarA;
      this.carB.speed = speeds.CarB;
    });
  }
}
