import 'zone.js';
import 'zone.js/testing';
import { describe, it, expect, beforeEach, afterEach, beforeAll } from 'vitest';
import { TestBed, getTestBed } from '@angular/core/testing';
import { BrowserDynamicTestingModule, platformBrowserDynamicTesting } from '@angular/platform-browser-dynamic/testing';
import { By } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { HeaderComponent } from './header.component';
import { UserService } from '../auth/services/user.service';
import { of } from 'rxjs';

describe('HeaderComponent', () => {
  beforeAll(() => {
    getTestBed().initTestEnvironment(BrowserDynamicTestingModule, platformBrowserDynamicTesting());
  });

  const createAuthStateMock = (state: 'authenticated' | 'unauthenticated' | 'loading') =>
    ({
      authState: of(state),
      currentUser: of(state === 'authenticated' ? { username: 'testuser', email: 'test@example.com', bio: '', image: null, token: 'tok' } : null),
    } as unknown as UserService);

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HeaderComponent],
      providers: [provideRouter([])],
    });
  });

  afterEach(() => {
    TestBed.resetTestingModule();
  });

  it('should show Drafts link for authenticated users', async () => {
    TestBed.overrideProvider(UserService, { useValue: createAuthStateMock('authenticated') });
    const fixture = TestBed.createComponent(HeaderComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const links = fixture.debugElement.queryAll(By.css('a.nav-link'));
    const labels = links.map(l => l.nativeElement.textContent.trim());
    expect(labels.some(t => t.includes('Drafts'))).toBe(true);
  });

  it('should not show Drafts link for unauthenticated users', async () => {
    TestBed.overrideProvider(UserService, { useValue: createAuthStateMock('unauthenticated') });
    const fixture = TestBed.createComponent(HeaderComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const links = fixture.debugElement.queryAll(By.css('a.nav-link'));
    const labels = links.map(l => l.nativeElement.textContent.trim());
    expect(labels.some(t => t.includes('Drafts'))).toBe(false);
  });

  it('should link Drafts to /drafts', async () => {
    TestBed.overrideProvider(UserService, { useValue: createAuthStateMock('authenticated') });
    const fixture = TestBed.createComponent(HeaderComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const links = fixture.debugElement.queryAll(By.css('a.nav-link'));
    const draftsLink = links.find(l => l.nativeElement.textContent.includes('Drafts'));
    expect(draftsLink).toBeTruthy();
    expect(draftsLink?.nativeElement.getAttribute('href')).toBe('/drafts');
  });
});
