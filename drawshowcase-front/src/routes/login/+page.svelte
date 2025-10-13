<script>
	import { browser } from '$app/environment';
	import { goto } from '$app/navigation';
	import BorderBeam from '$lib/components/borderBeam.svelte';
	import Button from '$lib/components/button.svelte';
	import ButtonBorder from '$lib/components/buttonBorder.svelte';
	import Particles from '$lib/components/particles.svelte';
	let message = 'Login';
	let email = $state('');
	let password = $state('');

	function handleClick() {
		if (browser) {
			goto('/home', { replaceState: true });
		}
	}
</script>

<div
	class="relative flex h-screen w-screen flex-col items-center justify-center overflow-hidden rounded-lg md:shadow-xl"
>
	<Particles className="absolute -z-10 inset-0" refresh={true} />
	<div
		class="relative h-fit w-fit rounded-lg border border-gray-700/70 bg-gradient-to-b from-background2 to-gray-800 px-32 py-8"
	>
		<BorderBeam size={80} duration={5} />
		<form
			method="POST"
			action="?/login"
			class=" flex h-full w-full flex-col items-center justify-center gap-y-4"
			onsubmit={handleClick}
		>
			<span
				class="pointer-events-none bg-gradient-to-b from-indigo-1 to-indigo-2 bg-clip-text text-center text-6xl leading-none font-semibold whitespace-pre-wrap text-transparent dark:from-sageGreen dark:to-indigo-2"
			>
				Drawshowcase
			</span>
			<div class="flex h-full w-full flex-col items-center justify-center">
				<label class="w-10/12 text-black">
					Email
					<input type="text" bind:value={email} placeholder="Enter your email" class="" />
				</label>
				<label class="w-10/12">
					Password
					<input
						type="text"
						bind:value={password}
						placeholder="Enter your password"
						class="bg-transparent text-black"
					/>
				</label>
			</div>
			<ButtonBorder
				size={'10/12'}
				buttonText={'Login'}
				color={'deepNavy'}
				borderSize={'2'}
			/>
			<!-- <Button
				size={'10/12'}
				color1={'deepNavy'}
				color2={'background2'}
				dir={'r'}
				buttonText={message}
			/> -->
		</form>
	</div>
</div>
