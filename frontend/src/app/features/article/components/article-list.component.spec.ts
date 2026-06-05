import 'zone.js';
import 'zone.js/testing';
import { describe, it, expect, beforeEach, afterEach, beforeAll, vi } from 'vitest';
import { TestBed, getTestBed } from '@angular/core/testing';
import { BrowserDynamicTestingModule, platformBrowserDynamicTesting } from '@angular/platform-browser-dynamic/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ArticleListComponent } from './article-list.component';
import { ArticlesService } from '../services/articles.service';
import { LoadingState } from '../../../core/models/loading-state.model';

const mockArticle = {
  slug: 'test-article',
  title: 'Test Article',
  description: 'Test description',
  body: 'Test body',
  tagList: ['test'],
  createdAt: '2026-01-01',
  updatedAt: '2026-01-01',
  favorited: false,
  favoritesCount: 0,
  readCount: 0,
  author: { username: 'testuser', bio: '', image: null, following: false },
};

describe('ArticleListComponent', () => {
  beforeAll(() => {
    getTestBed().initTestEnvironment(BrowserDynamicTestingModule, platformBrowserDynamicTesting());
  });

  let mockService: { query: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    mockService = { query: vi.fn().mockReturnValue(of({ articles: [], articlesCount: 0 })) };
    TestBed.configureTestingModule({
      imports: [ArticleListComponent],
      providers: [
        provideRouter([]),
        { provide: ArticlesService, useValue: mockService },
      ],
    });
  });

  afterEach(() => {
    TestBed.resetTestingModule();
  });

  it('should show loading state initially', () => {
    const fixture = TestBed.createComponent(ArticleListComponent);
    fixture.componentInstance.config = { type: 'all', filters: {} };
    fixture.componentInstance.limit = 20;

    expect(fixture.componentInstance.loading()).toBe(LoadingState.NOT_LOADED);
  });

  it('should show empty feed message when no articles returned', async () => {
    mockService.query = vi.fn().mockReturnValue(of({ articles: [], articlesCount: 0 }));

    const fixture = TestBed.createComponent(ArticleListComponent);
    fixture.componentRef.setInput('limit', 20);
    fixture.componentRef.setInput('config', { type: 'all', filters: {} });
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const text = fixture.nativeElement.textContent;
    expect(text).toContain('No articles are here');
  });

  it('should render articles when data is provided', async () => {
    const articles = [mockArticle, { ...mockArticle, slug: 'article-2', title: 'Second Article' }];
    mockService.query = vi.fn().mockReturnValue(of({ articles, articlesCount: 2 }));

    const fixture = TestBed.createComponent(ArticleListComponent);
    fixture.componentRef.setInput('limit', 20);
    fixture.componentRef.setInput('config', { type: 'all', filters: {} });
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    expect(fixture.componentInstance.results().length).toBe(2);
  });

  it('should calculate total pages from articlesCount and limit', async () => {
    const articles = Array.from({ length: 5 }, (_, i) => ({ ...mockArticle, slug: `a-${i}`, title: `Article ${i}` }));
    mockService.query = vi.fn().mockReturnValue(of({ articles, articlesCount: 45 }));

    const fixture = TestBed.createComponent(ArticleListComponent);
    fixture.componentRef.setInput('limit', 20);
    fixture.componentRef.setInput('config', { type: 'all', filters: {} });
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    // 45 articles / 20 per page = 3 pages (ceil)
    expect(fixture.componentInstance.totalPages().length).toBe(3);
  });
});
