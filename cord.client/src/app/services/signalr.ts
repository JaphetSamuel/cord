import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

@Injectable({
  providedIn: 'root',
})
export class SignalrService {
  private connection: signalR.HubConnection;

  public constructor() {
    this.connection = null!;
  }

  async initializeConnection(): Promise<void> {
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl("/hubs/chat")
      .withAutomaticReconnect()
      .build();

    this.connection.on("ReceiveMessage", (message: any) => {
      // message is MessageDto
      this.onMessageReceived(message);
    });

    await this.connection.start();
  }

  private onMessageReceived(message: any): void {
    // Handle received message
    console.log("Message received:", message);
  }
}
