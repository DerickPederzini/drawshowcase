<script lang="ts">
	import Navbar from '$lib/components/navbar.svelte';
	import TransparentButton from '$lib/components/buttons/transparentButton.svelte';

	let section = $state(0);
	let isActivePost = $state(true);
	let isActiveLike = $state(false);
	let isActiveComment = $state(false);

	const handleSectionChange = (sectionId: number) => {
		section = sectionId;
		if (sectionId == 1) {
			isActivePost = true;
			isActiveLike = false;
			isActiveComment = false;
		}
		if (sectionId == 2) {
			isActiveLike = true;
			isActivePost = false;
			isActiveComment = false;
		}
		if (sectionId == 3) {
			isActiveComment = true;
			isActivePost = false;
			isActiveLike = false;
		}
	};
</script>

<div class="bg-[var(--color-background)] flex overflow-hidden">
	<Navbar />

	<main class="flex w-full">
		<figure class="h-50 w-full bg-accent-1"></figure>

		<section class="flex items-center gap-1 px-8 py-4">
			<figure class="h-16 w-16 rounded-full bg-accent-1"></figure>
			<div class="mx-4 flex flex-col gap-y-0">
				<span class="text-3xl">Himmel</span>
				<span class="text-xs">u/Derick_Pederzini</span>
			</div>
		</section>
		<section class="flex w-screen justify-around">
			<TransparentButton buttonText={'Posts'} onClick={() => handleSectionChange(1)} isActive={isActivePost} />
			<TransparentButton buttonText={'Likes'} onClick={() => handleSectionChange(2)} isActive={isActiveLike} />
			<TransparentButton
				buttonText={'Comments'}
				onClick={() => handleSectionChange(3)}
				isActive={isActiveComment}
			/>
		</section>
		{#if section == 1}
			<section>a</section>
		{:else if section == 2}
			<section>b</section>
		{:else}
			<section>c</section>
		{/if}
	</main>
</div>
