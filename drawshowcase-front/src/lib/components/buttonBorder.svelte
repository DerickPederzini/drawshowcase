<script lang="ts">
	let { buttonText, onClick } = $props();
</script>

<a
	href="#"
	onclick={(e) => {
		(e.preventDefault(), onClick());
	}}
	class=" no-underline hover:underline
    w-10/12 border-4 border-indigoBase rounded-lg py-3 text-center text-white"
>
	{buttonText}
</a>

