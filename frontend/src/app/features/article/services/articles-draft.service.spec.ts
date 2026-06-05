import 'zone.js';
import 'zone.js/testing';
import { describe, it, expect, beforeEach, afterEach, beforeAll } from 'vitest';
import { TestBed, getTestBed } from '@angular/core/testing';
import { BrowserDynamicTestingModule, platformBrowserDynamicTesting } from '@angular/platform-browser-dynamic/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { firstValueFrom } from 'rxjs';
import { ArticlesService } from './articles.service';
import { Article } from '../models/article.model';

describe('ArticlesService - draft methods', () => {
  beforeAll(() => {
    getTestBed().initTestEnvironment(BrowserDynamicTestingModule, platformBrowserDynamicTesting());
  });
  let service: ArticlesService;
  let httpMock: HttpTestingController;

  const mockArticle: Article = {
    slug: 'draft-slug',
    title: 'Draft Title',
    description: 'Draft description',
    body: 'Draft body',
    tagList: ['test'],
    createdAt: '2026-06-04',
    updatedAt: '2026-06-04',
    favorited: false,
    favoritesCount: 0,
    readCount: 0,
    author: {
      username: 'testuser',
      bio: '',
      image: null,
      following: false,
    },
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ArticlesService],
    });
    service = TestBed.inject(ArticlesService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    TestBed.resetTestingModule();
  });

  describe('createDraft', () => {
    it('should POST to /articles/drafts', async () => {
      const newDraft: Partial<Article> = {
        title: 'Draft Title',
        description: 'Draft description',
        body: 'Draft body',
      };
      const promise = firstValueFrom(service.createDraft(newDraft));
      const req = httpMock.expectOne('/articles/drafts');
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({ article: newDraft });
      req.flush({ article: mockArticle });
      const article = await promise;
      expect(article.slug).toBe('draft-slug');
    });
  });

  describe('queryDrafts', () => {
    it('should GET /articles/drafts with pagination params', async () => {
      const promise = firstValueFrom(service.queryDrafts({ limit: 10, offset: 0 }));
      const req = httpMock.expectOne(r => r.url === '/articles/drafts');
      expect(req.request.method).toBe('GET');
      expect(req.request.params.get('limit')).toBe('10');
      expect(req.request.params.get('offset')).toBe('0');
      req.flush({ articles: [mockArticle], articlesCount: 1 });
      const result = await promise;
      expect(result.articles).toHaveLength(1);
      expect(result.articlesCount).toBe(1);
    });

    it('should return empty list when no drafts', async () => {
      const promise = firstValueFrom(service.queryDrafts({}));
      const req = httpMock.expectOne(r => r.url === '/articles/drafts');
      req.flush({ articles: [], articlesCount: 0 });
      const result = await promise;
      expect(result.articles).toHaveLength(0);
    });
  });

  describe('getDraft', () => {
    it('should GET /articles/drafts/:slug', async () => {
      const promise = firstValueFrom(service.getDraft('draft-slug'));
      const req = httpMock.expectOne('/articles/drafts/draft-slug');
      expect(req.request.method).toBe('GET');
      req.flush({ article: mockArticle });
      const article = await promise;
      expect(article.slug).toBe('draft-slug');
    });
  });

  describe('updateDraft', () => {
    it('should PUT to /articles/drafts/:slug', async () => {
      const update: Partial<Article> = { slug: 'draft-slug', title: 'Updated Title' };
      const promise = firstValueFrom(service.updateDraft(update));
      const req = httpMock.expectOne('/articles/drafts/draft-slug');
      expect(req.request.method).toBe('PUT');
      req.flush({ article: { ...mockArticle, ...update } });
      const article = await promise;
      expect(article.title).toBe('Updated Title');
    });
  });

  describe('publishDraft', () => {
    it('should POST to /articles/drafts/:slug/publish', async () => {
      const data: Partial<Article> = { slug: 'draft-slug', title: 'Final Title' };
      const promise = firstValueFrom(service.publishDraft(data));
      const req = httpMock.expectOne('/articles/drafts/draft-slug/publish');
      expect(req.request.method).toBe('POST');
      req.flush({ article: { ...mockArticle, ...data } });
      const article = await promise;
      expect(article.title).toBe('Final Title');
    });
  });
});
