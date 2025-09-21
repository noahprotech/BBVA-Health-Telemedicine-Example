import { Component, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';
import { AppointmentService } from '../../core/services/appointment.service';
import { ChatService } from '../../core/services/chat.service';
import { Appointment, AppointmentStatus } from '../../core/models/appointment.model';

declare var JitsiMeetExternalAPI: any;

@Component({
  selector: 'app-video-call',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatToolbarModule,
    MatChipsModule,
    MatProgressSpinnerModule
  ],
  template: `
    <div class="video-call-container">
      <mat-toolbar class="call-toolbar">
        <span class="call-title">Video Consultation</span>
        <div class="call-info">
          <mat-chip *ngIf="appointment" class="status-chip">
            {{ getStatusString(appointment.status) }}
          </mat-chip>
          <span class="call-time">{{ callDuration }}</span>
        </div>
        <div class="call-actions">
          <button mat-icon-button (click)="toggleMute()" [class.muted]="isMuted">
            <mat-icon>{{ isMuted ? 'mic_off' : 'mic' }}</mat-icon>
          </button>
          <button mat-icon-button (click)="toggleVideo()" [class.video-off]="!isVideoOn">
            <mat-icon>{{ isVideoOn ? 'videocam' : 'videocam_off' }}</mat-icon>
          </button>
          <button mat-icon-button (click)="toggleChat()">
            <mat-icon>chat</mat-icon>
          </button>
          <button mat-icon-button (click)="endCall()" class="end-call">
            <mat-icon>call_end</mat-icon>
          </button>
        </div>
      </mat-toolbar>

      <div class="call-content">
        <div class="video-section">
          <div #jitsiContainer class="jitsi-container">
            <div *ngIf="!isJitsiLoaded" class="loading-container">
              <mat-spinner></mat-spinner>
              <p>Connecting to video call...</p>
            </div>
          </div>
        </div>

        <div class="chat-section" [class.hidden]="!showChat">
          <div class="chat-header">
            <h3>Chat</h3>
            <button mat-icon-button (click)="toggleChat()">
              <mat-icon>close</mat-icon>
            </button>
          </div>
          <div class="chat-messages" #chatMessages>
            <div *ngFor="let message of messages" class="message" [class.sent]="message.sent">
              <div class="message-content">{{ message.content }}</div>
              <div class="message-time">{{ message.timestamp | date:'short' }}</div>
            </div>
          </div>
          <div class="chat-input">
            <input 
              type="text" 
              [(ngModel)]="newMessage" 
              (keyup.enter)="sendMessage()"
              placeholder="Type a message..."
              class="message-input">
            <button mat-icon-button (click)="sendMessage()" [disabled]="!newMessage.trim()">
              <mat-icon>send</mat-icon>
            </button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .video-call-container {
      height: 100vh;
      display: flex;
      flex-direction: column;
      background: #000;
    }
    
    .call-toolbar {
      background: #1976d2;
      color: white;
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 0 16px;
      height: 64px;
    }
    
    .call-title {
      font-size: 1.2rem;
      font-weight: 500;
    }
    
    .call-info {
      display: flex;
      align-items: center;
      gap: 16px;
    }
    
    .status-chip {
      background-color: rgba(255, 255, 255, 0.2);
      color: white;
    }
    
    .call-time {
      font-family: monospace;
      font-size: 1.1rem;
    }
    
    .call-actions {
      display: flex;
      gap: 8px;
    }
    
    .call-actions button {
      color: white;
    }
    
    .call-actions button.muted {
      background-color: #f44336;
    }
    
    .call-actions button.video-off {
      background-color: #f44336;
    }
    
    .call-actions button.end-call {
      background-color: #f44336;
    }
    
    .call-content {
      flex: 1;
      display: flex;
      position: relative;
    }
    
    .video-section {
      flex: 1;
      position: relative;
    }
    
    .jitsi-container {
      width: 100%;
      height: 100%;
      position: relative;
    }
    
    .loading-container {
      position: absolute;
      top: 50%;
      left: 50%;
      transform: translate(-50%, -50%);
      text-align: center;
      color: white;
    }
    
    .chat-section {
      width: 300px;
      background: white;
      border-left: 1px solid #ddd;
      display: flex;
      flex-direction: column;
    }
    
    .chat-section.hidden {
      display: none;
    }
    
    .chat-header {
      padding: 16px;
      border-bottom: 1px solid #ddd;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    
    .chat-header h3 {
      margin: 0;
    }
    
    .chat-messages {
      flex: 1;
      overflow-y: auto;
      padding: 16px;
    }
    
    .message {
      margin-bottom: 12px;
    }
    
    .message.sent {
      text-align: right;
    }
    
    .message-content {
      background: #f1f1f1;
      padding: 8px 12px;
      border-radius: 18px;
      display: inline-block;
      max-width: 80%;
    }
    
    .message.sent .message-content {
      background: #1976d2;
      color: white;
    }
    
    .message-time {
      font-size: 0.8rem;
      color: #666;
      margin-top: 4px;
    }
    
    .chat-input {
      padding: 16px;
      border-top: 1px solid #ddd;
      display: flex;
      gap: 8px;
    }
    
    .message-input {
      flex: 1;
      padding: 8px 12px;
      border: 1px solid #ddd;
      border-radius: 20px;
      outline: none;
    }
    
    .message-input:focus {
      border-color: #1976d2;
    }
    
    @media (max-width: 768px) {
      .chat-section {
        position: absolute;
        top: 0;
        right: 0;
        height: 100%;
        z-index: 1000;
      }
    }
  `]
})
export class VideoCallComponent implements OnInit, OnDestroy {
  @ViewChild('jitsiContainer', { static: true }) jitsiContainer!: ElementRef;
  @ViewChild('chatMessages', { static: false }) chatMessages!: ElementRef;

  appointment: Appointment | null = null;
  isJitsiLoaded = false;
  isMuted = false;
  isVideoOn = true;
  showChat = false;
  callStartTime: Date | null = null;
  callDuration = '00:00';
  private callTimer: any;
  private jitsiApi: any;
  messages: any[] = [];
  newMessage = '';

  AppointmentStatus = AppointmentStatus;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private appointmentService: AppointmentService,
    private chatService: ChatService,
    private toastr: ToastrService,
    private spinner: NgxSpinnerService
  ) {}

  ngOnInit() {
    const appointmentId = this.route.snapshot.paramMap.get('appointmentId');
    if (appointmentId) {
      this.loadAppointment(parseInt(appointmentId));
    }
  }

  ngOnDestroy() {
    if (this.callTimer) {
      clearInterval(this.callTimer);
    }
    if (this.jitsiApi) {
      this.jitsiApi.dispose();
    }
  }

  loadAppointment(appointmentId: number) {
    this.spinner.show();
    this.appointmentService.getAppointment(appointmentId).subscribe({
      next: (appointment) => {
        this.appointment = appointment;
        this.startVideoCall();
        this.spinner.hide();
      },
      error: (error) => {
        this.toastr.error('Failed to load appointment');
        this.router.navigate(['/dashboard']);
        this.spinner.hide();
      }
    });
  }

  startVideoCall() {
    if (!this.appointment) return;

    this.appointmentService.joinAppointment(this.appointment.id).subscribe({
      next: (response) => {
        this.initializeJitsi(response.meetingUrl);
        this.startCallTimer();
      },
      error: (error) => {
        this.toastr.error('Failed to join video call');
        this.router.navigate(['/dashboard']);
      }
    });
  }

  initializeJitsi(meetingUrl: string) {
    const domain = 'meet.jit.si';
    const options = {
      roomName: meetingUrl.split('/').pop(),
      width: '100%',
      height: '100%',
      parentNode: this.jitsiContainer.nativeElement,
      userInfo: {
        displayName: 'User'
      },
      configOverwrite: {
        startWithAudioMuted: this.isMuted,
        startWithVideoMuted: !this.isVideoOn
      },
      interfaceConfigOverwrite: {
        TOOLBAR_BUTTONS: [
          'microphone', 'camera', 'closedcaptions', 'desktop', 'fullscreen',
          'fodeviceselection', 'hangup', 'profile', 'chat', 'recording',
          'livestreaming', 'etherpad', 'sharedvideo', 'settings', 'raisehand',
          'videoquality', 'filmstrip', 'invite', 'feedback', 'stats', 'shortcuts',
          'tileview', 'videobackgroundblur', 'download', 'help', 'mute-everyone'
        ]
      }
    };

    this.jitsiApi = new JitsiMeetExternalAPI(domain, options);

    this.jitsiApi.addEventListeners({
      readyToClose: () => {
        this.endCall();
      },
      participantLeft: (participant: any) => {
        console.log('Participant left:', participant);
      },
      participantJoined: (participant: any) => {
        console.log('Participant joined:', participant);
      },
      videoConferenceJoined: () => {
        this.isJitsiLoaded = true;
        this.toastr.success('Connected to video call');
      },
      videoConferenceLeft: () => {
        this.endCall();
      }
    });
  }

  startCallTimer() {
    this.callStartTime = new Date();
    this.callTimer = setInterval(() => {
      if (this.callStartTime) {
        const now = new Date();
        const diff = now.getTime() - this.callStartTime.getTime();
        const minutes = Math.floor(diff / 60000);
        const seconds = Math.floor((diff % 60000) / 1000);
        this.callDuration = `${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
      }
    }, 1000);
  }

  toggleMute() {
    if (this.jitsiApi) {
      this.jitsiApi.executeCommand('toggleAudio');
      this.isMuted = !this.isMuted;
    }
  }

  toggleVideo() {
    if (this.jitsiApi) {
      this.jitsiApi.executeCommand('toggleVideo');
      this.isVideoOn = !this.isVideoOn;
    }
  }

  toggleChat() {
    this.showChat = !this.showChat;
  }

  sendMessage() {
    if (this.newMessage.trim()) {
      const message = {
        content: this.newMessage,
        timestamp: new Date(),
        sent: true
      };
      this.messages.push(message);
      this.newMessage = '';
      this.scrollToBottom();
    }
  }

  scrollToBottom() {
    setTimeout(() => {
      if (this.chatMessages) {
        this.chatMessages.nativeElement.scrollTop = this.chatMessages.nativeElement.scrollHeight;
      }
    }, 100);
  }

  endCall() {
    if (this.jitsiApi) {
      this.jitsiApi.executeCommand('hangup');
    }
    this.router.navigate(['/dashboard']);
  }

  getStatusString(status: AppointmentStatus): string {
    switch (status) {
      case AppointmentStatus.Scheduled: return 'Scheduled';
      case AppointmentStatus.InProgress: return 'In Progress';
      case AppointmentStatus.Completed: return 'Completed';
      case AppointmentStatus.Cancelled: return 'Cancelled';
      case AppointmentStatus.NoShow: return 'No Show';
      default: return 'Unknown';
    }
  }
}
