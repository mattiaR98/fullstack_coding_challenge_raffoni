import { Injectable } from '@angular/core';
import { webSocket } from 'rxjs/webSocket';

@Injectable({ providedIn: 'root' })
export class SpeedService {
  private socket = webSocket<any>('ws://localhost:5262/ws');
  speeds$ = this.socket.asObservable();
}
