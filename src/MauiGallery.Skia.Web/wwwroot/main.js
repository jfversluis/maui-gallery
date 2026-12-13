import { dotnet } from './_framework/dotnet.js';

const { getAssemblyExports, getConfig, runMain } = await dotnet.create();

// Test hooks for checking every page (GalleryTour.cs): galleryTour.ids() and galleryTour.open(id).
const exports = await getAssemblyExports(getConfig().mainAssemblyName);
globalThis.galleryTour = {
    ids: () => exports.MauiGallery.GalleryTour.Ids().split(','),
    open: id => exports.MauiGallery.GalleryTour.Open(id),
};

await runMain();
