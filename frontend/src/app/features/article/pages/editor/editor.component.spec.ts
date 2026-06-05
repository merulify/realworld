import 'zone.js';
import 'zone.js/testing';
import { describe, it, expect, beforeEach, afterEach, beforeAll, vi } from 'vitest';
import { TestBed, getTestBed } from '@angular/core/testing';
import { BrowserDynamicTestingModule, platformBrowserDynamicTesting } from '@angular/platform-browser-dynamic/testing';
import { provideRouter } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { of } from 'rxjs';
import EditorComponent from './editor.component';
import { ArticlesService } from '../../services/articles.service';
import { UserService } from '../../../../core/auth/services/user.service';
import { By } from '@angular/platform-browser';

const mockUser = { username: 'testuser', email: 'test@example.com', bio: '', image: null, token: 'tok' };

const mockArticle = {
  slug: 'my-draft',
  title: 'My Draft',
  description: 'Desc',
  body: 'Body',
  tagList: ['tag1'],
  createdAt: '2026-06-04',
  updatedAt: '2026-06-04',
  favorited: false,
  favoritesCount: 0,
  readCount: 0,
  author: { username: 'testuser', bio: '', image: null, following: false },
};

function createRouteSnapshot(params: Record<string, string> = {}, queryParams: Record<string, string> = {}) {
  return { snapshot: { params, queryParams } } as unknown as ActivatedRoute;
}

describe('EditorComponent', () => {
  beforeAll(() => {
    getTestBed().initTestEnvironment(BrowserDynamicTestingModule, platformBrowserDynamicTesting());
  });

  let mockArticleService: {
    createDraft: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    get: ReturnType<typeof vi.fn>;
    getDraft: ReturnType<typeof vi.fn>;
    updateDraft: ReturnType<typeof vi.fn>;
    publishDraft: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    mockArticleService = {
      createDraft: vi.fn().mockReturnValue(of(mockArticle)),
      create: vi.fn().mockReturnValue(of(mockArticle)),
      update: vi.fn().mockReturnValue(of(mockArticle)),
      get: vi.fn().mockReturnValue(of(mockArticle)),
      getDraft: vi.fn().mockReturnValue(of(mockArticle)),
      updateDraft: vi.fn().mockReturnValue(of(mockArticle)),
      publishDraft: vi.fn().mockReturnValue(of(mockArticle)),
    };
    TestBed.configureTestingModule({
      imports: [EditorComponent],
      providers: [
        provideRouter([]),
        { provide: UserService, useValue: { getCurrentUser: () => of({ user: mockUser }), isAuthenticated: of(true) } },
        { provide: ActivatedRoute, useValue: createRouteSnapshot() },
        { provide: ArticlesService, useValue: mockArticleService },
      ],
    });
  });

  afterEach(() => {
    TestBed.resetTestingModule();
  });

  it('should show Save Draft button when creating a new article', () => {
    const fixture = TestBed.createComponent(EditorComponent);
    fixture.detectChanges();
    const labels = fixture.debugElement.queryAll(By.css('button')).map(b => b.nativeElement.textContent.trim());
    expect(labels.some(t => t.includes('Save Draft'))).toBe(true);
  });

  it('should show Publish Article button when creating a new article', () => {
    const fixture = TestBed.createComponent(EditorComponent);
    fixture.detectChanges();
    const labels = fixture.debugElement.queryAll(By.css('button')).map(b => b.nativeElement.textContent.trim());
    expect(labels.some(t => t.includes('Publish Article'))).toBe(true);
  });

  it('should show Publish Draft when in draft mode', () => {
    const fixture = TestBed.createComponent(EditorComponent);
    fixture.detectChanges(); // run ngOnInit first
    fixture.componentInstance.isDraftMode.set(true);
    fixture.detectChanges(); // re-render after signal change
    const labels = fixture.debugElement.queryAll(By.css('button')).map(b => b.nativeElement.textContent.trim());
    expect(labels.some(t => t.includes('Publish Draft'))).toBe(true);
  });

  it('should call createDraft when Save Draft is called on a new article', async () => {
    const fixture = TestBed.createComponent(EditorComponent);
    fixture.detectChanges();
    fixture.componentInstance.articleForm.patchValue({ title: 'T', description: 'D', body: 'B' });
    fixture.componentInstance.saveDraft();
    await fixture.whenStable();
    expect(mockArticleService.createDraft).toHaveBeenCalled();
  });
});
