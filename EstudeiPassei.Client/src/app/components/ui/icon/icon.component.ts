import { Component, Input, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-icon',
  standalone: true,
  imports: [CommonModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <svg 
      [attr.width]="size" 
      [attr.height]="size" 
      [attr.viewBox]="viewBox" 
      [attr.fill]="fill" 
      [attr.stroke]="stroke" 
      [attr.stroke-width]="strokeWidth" 
      stroke-linecap="round" 
      stroke-linejoin="round"
      [attr.class]="cssClass">
      
      <ng-container [ngSwitch]="name">
        
        <g *ngSwitchCase="'add'">
          <path d="M12 5v14M5 12h14"/>
        </g>
        <g *ngSwitchCase="'trash'">
          <polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/><path d="M10 11v6M14 11v6"/>
        </g>
        <g *ngSwitchCase="'trash-simple'">
          <polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/>
        </g>
        <g *ngSwitchCase="'edit'">
          <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"/><path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"/>
        </g>
        <g *ngSwitchCase="'empty-ws'">
          <path d="M3 3h18v18H3z"/><path d="M3 9h18M9 21V9"/>
        </g>

        
        <g *ngSwitchCase="'logo'">
          <path d="M22 10 12 5 2 10l10 5 10-5Z" />
          <path d="M6 12v5c0 1.65 2.7 3 6 3s6-1.35 6-3v-5" />
          <path d="M22 10v5.5" />
        </g>
        <g *ngSwitchCase="'theme-light'">
          <circle cx="12" cy="12" r="4"/><path d="M12 2v2M12 20v2M4.93 4.93l1.41 1.41M17.66 17.66l1.41 1.41M2 12h2M20 12h2M6.34 17.66l-1.41 1.41M19.07 4.93l-1.41 1.41"/>
        </g>
        <g *ngSwitchCase="'theme-dark'">
          <path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z"/>
        </g>
        <g *ngSwitchCase="'chevron-down'">
          <polyline points="6 9 12 15 18 9"/>
        </g>
        <g *ngSwitchCase="'password'">
          <rect x="3" y="11" width="18" height="11" rx="2"/><path d="M7 11V7a5 5 0 0 1 10 0v4"/>
        </g>
        <g *ngSwitchCase="'logout'">
          <path d="M9 21H5a2 2 0 0 1-2-2V5"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/>
        </g>
        <g *ngSwitchCase="'linkedin'">
          <path d="M20.447 20.452h-3.554v-5.569c0-1.328-.027-3.037-1.852-3.037-1.853 0-2.136 1.445-2.136 2.939v5.667H9.351V9h3.414v1.561h.046c.477-.9 1.637-1.85 3.37-1.85 3.601 0 4.267 2.37 4.267 5.455v6.286zM5.337 7.433c-1.144 0-2.063-.926-2.063-2.065 0-1.138.92-2.063 2.063-2.063 1.14 0 2.064.925 2.064 2.063 0 1.139-.925 2.065-2.064 2.065zm1.782 13.019H3.555V9h3.564v11.452zM22.225 0H1.771C.792 0 0 .774 0 1.729v20.542C0 23.227.792 24 1.771 24h20.451C23.2 24 24 23.227 24 22.271V1.729C24 .774 23.2 0 22.222 0h.003z" stroke="none" fill="currentColor"/>
        </g>
        <g *ngSwitchCase="'arrow-right'">
          <path d="M5 12h14M12 5l7 7-7 7"/>
        </g>
        <g *ngSwitchCase="'focus'">
          <circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>
        </g>
        <g *ngSwitchCase="'error'">
          <circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/>
        </g>

        
        <g *ngSwitchCase="'play'">
          <polygon points="5 3 19 12 5 21 5 3"/>
        </g>
        <g *ngSwitchCase="'pause-square'">
          <rect x="3" y="3" width="18" height="18" rx="2" ry="2"/>
        </g>
        <g *ngSwitchCase="'pause-bars'">
          <rect x="6" y="4" width="4" height="16"/><rect x="14" y="4" width="4" height="16"/>
        </g>
        <g *ngSwitchCase="'reset'">
          <path d="M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8"/><path d="M3 3v5h5"/>
        </g>
        <g *ngSwitchCase="'music'">
          <path d="M9 18V5l12-2v13"/><circle cx="6" cy="18" r="3"/><circle cx="18" cy="16" r="3"/>
        </g>

        
        <g *ngSwitchCase="'tab-tasks'">
          <path d="M9 11l3 3L22 4"/><path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11"/>
        </g>
        <g *ngSwitchCase="'tab-notes'">
          <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"/><path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"/>
        </g>
        <g *ngSwitchCase="'tab-flashcards'">
          <rect x="2" y="3" width="20" height="14" rx="2"/><path d="M8 21h8M12 17v4"/>
        </g>

        
        <g *ngSwitchCase="'drag-grip'">
          <circle cx="9" cy="5" r="1"/><circle cx="9" cy="12" r="1"/><circle cx="9" cy="19" r="1"/>
          <circle cx="15" cy="5" r="1"/><circle cx="15" cy="12" r="1"/><circle cx="15" cy="19" r="1"/>
        </g>
        <g *ngSwitchCase="'notes-mini'">
          <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"/><line x1="18" y1="2" x2="22" y2="6"/><path d="M7.5 15.5l9-9"/>
        </g>
        <g *ngSwitchCase="'close'">
          <path d="M18 6L6 18M6 6l12 12"/>
        </g>
        <g *ngSwitchCase="'check'">
          <polyline points="20 6 9 17 4 12"/>
        </g>
      </ng-container>
    </svg>
  `,
  styles: [`
    :host {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      line-height: 0;
    }
    svg {
      display: block;
    }
  `]
})
export class IconComponent {
  @Input() name!: string;
  @Input() size: number | string = 14;
  @Input() viewBox = "0 0 24 24";
  @Input() fill = "none";
  @Input() stroke = "currentColor";
  @Input() strokeWidth: number | string = 2;
  @Input() cssClass = "";
}
