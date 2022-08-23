import * as signalR from '@microsoft/signalr';
import {LogLevel} from '@microsoft/signalr';
import {Subject} from "rxjs";

export type ClientMethod = { name: string; method: (...args: any[]) => void };

export abstract class SignalrService {
  protected abstract clientMethods: ClientMethod[];
  private readonly hubUrl: string;
  private _connectionId = new Subject<string>();
  public readonly connectionId$ = this._connectionId.asObservable();

  private connection?: signalR.HubConnection;

  protected constructor(hubUrl: string) {
    this.hubUrl = hubUrl;
  }

  protected initiateConnection(): Promise<void> {
    return new Promise((resolve, reject) => {
      this.connection = new signalR.HubConnectionBuilder()
        .withUrl(this.hubUrl) // the SignalR server url
        .configureLogging(LogLevel.Warning)
        .build();

      this.setSignalrClientMethods();

      this.connection
        .start()
        .then(() => {
          let id = this.connection?.connectionId;
          console.info(`SignalR connection to ${this.hubUrl} success! connectionId: ${id}`);
          this._connectionId.next(id!);
          resolve();
        })
        .catch((error) => {
          console.error(`SignalR connection to ${this.hubUrl} error: ${error}`);
          reject();
        });
    });
  }

  private setSignalrClientMethods(): void {
    this.clientMethods.forEach(m => this.connection?.on(m.name, m.method));
  }
}
